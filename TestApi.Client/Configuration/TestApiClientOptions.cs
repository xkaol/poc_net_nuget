namespace TestApi.Client.Configuration;

/// <summary>
/// Configuration options for the TestApi client.
/// </summary>
public class TestApiClientOptions
{
    /// <summary>
    /// Base URL of the Test API. Defaults to <c>https://api.test.com</c>.
    /// </summary>
    public string BaseUrl { get; set; } = "https://api.test.com";

    /// <summary>
    /// OAuth2 client credentials configuration. Set this to enable client-credentials authentication.
    /// </summary>
    public ClientCredentialsOptions? ClientCredentials { get; set; }
}
