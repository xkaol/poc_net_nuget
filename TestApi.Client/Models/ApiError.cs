using System.Text.Json.Serialization;

namespace TestApi.Client.Models;

/// <summary>
/// Represents an error response from the Test API.
/// </summary>
public sealed record ApiError
{
    /// <summary>Machine-readable error code.</summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>Human-readable error message.</summary>
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>Additional details about the error.</summary>
    [JsonPropertyName("details")]
    public string? Details { get; init; }
}
