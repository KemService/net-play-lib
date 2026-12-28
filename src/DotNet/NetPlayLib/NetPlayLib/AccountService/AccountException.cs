using System.Net;
using System.Text.Json;

namespace NetPlayLib.AccountService;

public class AccountException : Exception
{
    #region Fields

    public HttpStatusCode StatusCode { get; }
    public string ErrorCode { get; }
    public JsonElement ErrorData { get; }

    internal bool IsInvalidToken =>
        StatusCode == HttpStatusCode.Unauthorized && ErrorCode == "INVALID_TOKEN";

    #endregion

    #region Constructors

    internal AccountException(HttpStatusCode statusCode, string errorCode, string? message, JsonElement errorData)
        : base(string.IsNullOrWhiteSpace(message) ? errorCode : message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        ErrorData = errorData;
    }

    #endregion
}

