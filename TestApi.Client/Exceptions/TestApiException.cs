using System.Net;
using TestApi.Client.Models;

namespace TestApi.Client.Exceptions;

/// <summary>
/// Exception thrown when the Test API returns a non-success HTTP response.
/// </summary>
public sealed class TestApiException : Exception
{
    /// <summary>
    /// The HTTP status code returned by the API.
    /// </summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// The parsed error body, if available.
    /// </summary>
    public ApiError? Error { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="TestApiException"/>.
    /// </summary>
    public TestApiException(HttpStatusCode statusCode, ApiError? error = null)
        : base(BuildMessage(statusCode, error))
    {
        StatusCode = statusCode;
        Error = error;
    }

    /// <summary>
    /// Initializes a new instance of <see cref="TestApiException"/> with an inner exception.
    /// </summary>
    public TestApiException(HttpStatusCode statusCode, ApiError? error, Exception innerException)
        : base(BuildMessage(statusCode, error), innerException)
    {
        StatusCode = statusCode;
        Error = error;
    }

    private static string BuildMessage(HttpStatusCode statusCode, ApiError? error)
    {
        var message = $"TestApi request failed with status {(int)statusCode} ({statusCode})";
        if (error?.Message is not null)
        {
            message += $": {error.Message}";
        }

        return message;
    }
}
