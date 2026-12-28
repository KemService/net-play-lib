namespace NetPlayLib.GameRelay;

/// <summary>The outcome of a <c>Try</c> method.</summary>
public class RelayResult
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

    internal RelayResult(Exception? error)
    {
        Exception = error;
        ErrorCode = (error as RelayException)?.ErrorCode;
    }

    #endregion

    #region Running

    internal static async Task<RelayResult> RunAsync(Func<Task> action)
    {
        try
        {
            await action().ConfigureAwait(false);
            return new RelayResult(null);
        }
        catch (Exception error)
        {
            return new RelayResult(error);
        }
    }

    internal static async Task<RelayResult<T>> RunAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return new RelayResult<T>(await action().ConfigureAwait(false), null);
        }
        catch (Exception error)
        {
            return new RelayResult<T>(default, error);
        }
    }

    #endregion
}

/// <summary>The outcome of a <c>Try</c> method that returns a value.</summary>
public sealed class RelayResult<T> : RelayResult
{
    #region Fields

    /// <summary>The returned value. Only meaningful when <see cref="RelayResult.Success"/> is true.</summary>
    public T? Value { get; }

    #endregion

    #region Constructors

    internal RelayResult(T? value, Exception? error) : base(error) => Value = value;

    #endregion
}
