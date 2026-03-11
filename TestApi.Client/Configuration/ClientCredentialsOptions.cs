namespace TestApi.Client.Configuration;

/// <summary>
/// Options for OAuth2 client credentials authentication.
/// </summary>
public class ClientCredentialsOptions
{
    /// <summary>
    /// The OAuth2 client identifier.
    /// </summary>
    public required string ClientId { get; set; }

    /// <summary>
    /// The OAuth2 client secret.
    /// </summary>
    public required string ClientSecret { get; set; }

    /// <summary>
    /// The token endpoint URL used to obtain access tokens.
    /// </summary>
    public required string TokenEndpoint { get; set; }

    /// <summary>
    /// Optional scopes to request when obtaining a token.
    /// </summary>
    public string? Scopes { get; set; }
}
