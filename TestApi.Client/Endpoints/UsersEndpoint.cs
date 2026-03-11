using System.Net.Http.Json;
using System.Text.Json;
using TestApi.Client.Exceptions;
using TestApi.Client.Models;

namespace TestApi.Client.Endpoints;

internal sealed class UsersEndpoint : IUsersEndpoint
{
    private const string BasePath = "/api/users";
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public UsersEndpoint(HttpClient httpClient, JsonSerializerOptions jsonOptions)
    {
        _httpClient = httpClient;
        _jsonOptions = jsonOptions;
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(BasePath, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<User>>(_jsonOptions, cancellationToken) ?? [];
    }

    public async Task<User> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var response = await _httpClient.GetAsync($"{BasePath}/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<User>(_jsonOptions, cancellationToken)
            ?? throw new TestApiException(response.StatusCode);
    }

    public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        var response = await _httpClient.PostAsJsonAsync(BasePath, user, _jsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<User>(_jsonOptions, cancellationToken)
            ?? throw new TestApiException(response.StatusCode);
    }

    public async Task<User> UpdateAsync(string id, User user, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(user);

        var response = await _httpClient.PutAsJsonAsync($"{BasePath}/{id}", user, _jsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<User>(_jsonOptions, cancellationToken)
            ?? throw new TestApiException(response.StatusCode);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var response = await _httpClient.DeleteAsync($"{BasePath}/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        ApiError? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiError>(cancellationToken: cancellationToken);
        }
        catch (JsonException)
        {
            // Response body isn't valid JSON — that's fine, we'll throw without parsed error details.
        }

        throw new TestApiException(response.StatusCode, error);
    }
}
