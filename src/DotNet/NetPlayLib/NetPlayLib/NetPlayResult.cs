using NetPlayLib.AccountService;
using NetPlayLib.GameMatchMaking;

namespace NetPlayLib;

/// <summary>The outcome of a <c>Try</c> method.</summary>
public class NetPlayResult
{
    #region Fields

    /// <summary>
    /// Whether the operation succeeded.
    /// </summary>
    public bool Success => Exception is null;

    /// <summary>The server's <c>error_code</c>, or <c>null</c> when the failure did not come with one.</summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// The message of <see cref="Exception"/>, or null on success.
    /// </summary>
    public string? ErrorMessage => Exception?.Message;

    /// <summary>What the throwing method would have thrown, or <c>null</c> on success.</summary>
    public Exception? Exception { get; }

    #endregion

    #region Constructors

    internal NetPlayResult(Exception? error)
    {
        Exception = error;
        ErrorCode = (error as AccountException)?.ErrorCode ?? (error as MatchmakingException)?.ErrorCode;
    }

    #endregion

    #region Running

    internal static async Task<NetPlayResult> RunAsync(Func<Task> action)
    {
        try
        {
            await action().ConfigureAwait(false);
            return new NetPlayResult(null);
        }
        catch (Exception error)
        {
            return new NetPlayResult(error);
        }
    }

    internal static async Task<NetPlayResult<T>> RunAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return new NetPlayResult<T>(await action().ConfigureAwait(false), null);
        }
        catch (Exception error)
        {
            return new NetPlayResult<T>(default, error);
        }
    }

    #endregion
}

/// <summary>The outcome of a <c>Try</c> method that returns a value.</summary>
public sealed class NetPlayResult<T> : NetPlayResult
{
    #region Fields

    /// <summary>The returned value. Only meaningful when <see cref="NetPlayResult.Success"/> is true.</summary>
    public T? Value { get; }

    #endregion

    #region Constructors

    internal NetPlayResult(T? value, Exception? error) : base(error) => Value = value;

    #endregion
}
