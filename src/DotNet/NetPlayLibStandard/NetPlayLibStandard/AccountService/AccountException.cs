using System.Net;
using Newtonsoft.Json.Linq;

namespace NetPlayLib.AccountService;

/// <summary>
/// The Account Service rejected a request. Match on <see cref="ErrorCode"/>; <see cref="Exception.Message"/> is for display and logs.
/// </summary>
public class AccountException : Exception
{
    #region Fields

    /// <summary>
    /// The HTTP status of the response.
    /// </summary>
    public HttpStatusCode StatusCode { get; }
    /// <summary>
    /// The server's <c>error_code</c>, or <c>HTTP_ERROR</c> when the response had none.
    /// </summary>
    public string ErrorCode { get; }
    /// <summary>
    /// The <c>data</c> of the error response, when the server sent any.
    /// </summary>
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

