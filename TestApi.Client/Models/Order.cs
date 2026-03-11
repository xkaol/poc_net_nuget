using System.Text.Json.Serialization;

namespace TestApi.Client.Models;

/// <summary>
/// Represents an order resource from the Test API.
/// </summary>
public sealed record Order
{
    /// <summary>The order's unique identifier.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>The identifier of the user who placed the order.</summary>
    [JsonPropertyName("userId")]
    public required string UserId { get; init; }

    /// <summary>The total amount of the order.</summary>
    [JsonPropertyName("total")]
    public decimal Total { get; init; }

    /// <summary>The current status of the order.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
}
