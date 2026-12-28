using System.Net.Http.Headers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetPlayLib.GameRelay.Protocol;
using NetPlayLib.Utils;

namespace NetPlayLib.GameRelay.Http;

/// <summary>The relay's public HTTP API.</summary>
public sealed partial class RelayHttpClient : IDisposable
{
    #region Fields

    private readonly HttpClient http;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a client for one relay.
    /// </summary>
    /// <param name="baseUrl">The relay's HTTP address, for example <c>http://host:7778</c>.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="baseUrl"/> is null.</exception>
    /// <exception cref="System.ArgumentException">The URL is not an absolute http or https URL.</exception>
    public RelayHttpClient(Uri baseUrl)
    {
        if (baseUrl is null)
            throw new ArgumentNullException(nameof(baseUrl));
        if (baseUrl is not { IsAbsoluteUri: true, Scheme: "http" or "https" })
            throw new ArgumentException("An absolute http or https URL is required.", nameof(baseUrl));

        http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.AbsoluteUri.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(15),
            MaxResponseContentBufferSize = 64 * 1024
        };
    }

    #endregion

    #region Discovery

    /// <inheritdoc cref="IsHealthyAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public bool IsHealthy() =>
        Task.Run(() => IsHealthyAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Whether the process answers. This does not say that it accepts connections.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <exception cref="System.Net.Http.HttpRequestException">The relay could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The request was canceled or took longer than 15 seconds.</exception>
    public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync("healthz", cancellationToken).ConfigureAwait(false);
        return response.IsSuccessStatusCode;
    }

    /// <inheritdoc cref="GetProtocolsAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public RelayProtocols GetProtocols() =>
        Task.Run(() => GetProtocolsAsync()).GetAwaiter().GetResult();

    /// <summary>
    /// Reads which transports accept connections.
    /// </summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The transports and limits.</returns>
    /// <exception cref="RelayException">The server rejected the request. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The relay could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the request took longer than 15 seconds.</exception>
    /// <exception cref="System.IO.InvalidDataException">The response could not be read.</exception>
    public async Task<RelayProtocols> GetProtocolsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.GetAsync("api/protocols", cancellationToken).ConfigureAwait(false);
        var protocols = await ReadAsync<RelayProtocols>(response, cancellationToken).ConfigureAwait(false);
        if (protocols.Protocols.Any(item => item is null || item.Port is < 1 or > 65535))
            throw new InvalidDataException("Invalid relay protocol list.");
        return protocols;
    }

    #endregion

    #region Rooms

    /// <inheritdoc cref="CreateDirectRoomAsync"/>
    /// <remarks>Blocks the calling thread until the operation completes.</remarks>
    public DirectRoom CreateDirectRoom(int? maxPlayers = null) =>
        Task.Run(() => CreateDirectRoomAsync(maxPlayers)).GetAwaiter().GetResult();

    /// <summary>
    /// Creates a Direct room. Omit <paramref name="maxPlayers"/> to use the server's maximum.
    /// </summary>
    /// <param name="maxPlayers">Maximum players, or null.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The room and its secrets.</returns>
    /// <exception cref="RelayException">The server rejected the request. Match on <see cref="RelayException.ErrorCode"/>.</exception>
    /// <exception cref="System.Net.Http.HttpRequestException">The relay could not be reached.</exception>
    /// <exception cref="System.OperationCanceledException">The call was canceled through <paramref name="cancellationToken"/>, or the request took longer than 15 seconds.</exception>
    /// <exception cref="System.IO.InvalidDataException">The response could not be read.</exception>
    public async Task<DirectRoom> CreateDirectRoomAsync(int? maxPlayers = null,
        CancellationToken cancellationToken = default)
    {
        using var content = new ByteArrayContent(
            StrictJson.Serialize(new { maxPlayers }));
        content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        using var response = await http.PostAsync("api/rooms/direct", content, cancellationToken)
            .ConfigureAwait(false);
        return await ReadAsync<DirectRoom>(response, cancellationToken).ConfigureAwait(false);
    }

    #endregion

    #region Responses

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
        where T : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        var body = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
        Envelope envelope;
        try
        {
            envelope = RelayJson.Read<Envelope>(StrictJson.Parse(body));
        }
        catch (JsonException)
        {
            throw new InvalidDataException($"The relay answered {(int)response.StatusCode} without a JSON envelope.");
        }

        if (!envelope.Success || !response.IsSuccessStatusCode)
            throw new RelayException(null, envelope.ErrorCode, envelope.ErrorMessage);

        return RelayJson.Read<T>(envelope.Data ?? throw new InvalidDataException("The relay response has no data."));
    }

    #endregion

    #region Disposal

    /// <summary>
    /// Releases the HTTP client.
    /// </summary>
    public void Dispose() => http.Dispose();

    #endregion

    #region Nested types

    private sealed record Envelope(bool Success, string? ErrorCode, string? ErrorMessage, JToken? Data);

    #endregion
}
