using System.Net;
using Newtonsoft.Json.Linq;

namespace NetPlayLib.AccountService;

public class AccountException : Exception
{
    #region Fields

    public HttpStatusCode StatusCode { get; }
    public string ErrorCode { get; }
    public JToken ErrorData { get; }

    internal bool IsInvalidToken =>
        StatusCode == HttpStatusCode.Unauthorized && ErrorCode == "INVALID_TOKEN";

    #endregion

    #region Constructors

    internal AccountException(HttpStatusCode statusCode, string errorCode, string? message, JToken? errorData)
        : base(string.IsNullOrWhiteSpace(message) ? errorCode : message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        ErrorData = errorData ?? Newtonsoft.Json.Linq.JValue.CreateNull();
    }

    #endregion
}

