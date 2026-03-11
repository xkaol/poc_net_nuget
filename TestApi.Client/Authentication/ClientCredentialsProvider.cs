using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TestApi.Client.Configuration;
using Microsoft.Extensions.Options;

namespace TestApi.Client.Authentication;

/// <summary>
/// Authenticates requests using OAuth2 client credentials flow.
/// Caches the access token and refreshes it when expired.
/// </summary>
internal sealed class ClientCredentialsProvider : IAuthenticationProvider
{
    private readonly ClientCredentialsOptions _options;
    private readonly HttpClient _tokenHttpClient;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    private string? _accessToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;

    public ClientCredentialsProvider(
        IHttpClientFactory httpClientFactory,
        IOptions<TestApiClientOptions> options)
    {
        _options = options.Value.ClientCredentials
            ?? throw new InvalidOperationException(
                "ClientCredentials options must be configured to use ClientCredentialsProvider.");

        _tokenHttpClient = httpClientFactory.CreateClient("TestApi.Token");
    }

    public async Task ApplyAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        var token = await GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    private async Task<string> GetTokenAsync(CancellationToken cancellationToken)
    {
        if (_accessToken is not null && DateTimeOffset.UtcNow < _expiresAt)
        {
            return _accessToken;
        }

        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            // Double-check after acquiring the lock
            if (_accessToken is not null && DateTimeOffset.UtcNow < _expiresAt)
            {
                return _accessToken;
            }

            var requestBody = new FormUrlEncodedContent(BuildTokenRequestParameters());
            var response = await _tokenHttpClient.PostAsync(_options.TokenEndpoint, requestBody, cancellationToken);
            response.EnsureSuccessStatusCode();

            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>(cancellationToken)
                ?? throw new InvalidOperationException("Token endpoint returned an empty response.");

            _accessToken = tokenResponse.AccessToken;
            // Refresh 60 seconds before actual expiry to avoid edge-case failures
            _expiresAt = DateTimeOffset.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 60);

            return _accessToken;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private List<KeyValuePair<string, string>> BuildTokenRequestParameters()
    {
        var parameters = new List<KeyValuePair<string, string>>
        {
            new("grant_type", "client_credentials"),
            new("client_id", _options.ClientId),
            new("client_secret", _options.ClientSecret),
        };

        if (!string.IsNullOrWhiteSpace(_options.Scopes))
        {
            parameters.Add(new("scope", _options.Scopes));
        }

        return parameters;
    }

    private sealed record TokenResponse
    {
        [JsonPropertyName("access_token")]
        public required string AccessToken { get; init; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; init; }

        [JsonPropertyName("token_type")]
        public string? TokenType { get; init; }
    }
}
