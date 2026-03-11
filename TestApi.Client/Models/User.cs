using System.Text.Json.Serialization;

namespace TestApi.Client.Models;

/// <summary>
/// Represents a user resource from the Test API.
/// </summary>
public sealed record User
{
    /// <summary>The user's unique identifier.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The user's display name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>The user's email address.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }
}
