using System.Net.Http.Json;
using System.Text.Json;
using TestApi.Client.Exceptions;
using TestApi.Client.Models;

namespace TestApi.Client.Endpoints;

internal sealed class OrdersEndpoint : IOrdersEndpoint
{
    private const string BasePath = "/api/orders";
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public OrdersEndpoint(HttpClient httpClient, JsonSerializerOptions jsonOptions)
    {
        _httpClient = httpClient;
        _jsonOptions = jsonOptions;
    }

    public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(BasePath, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<Order>>(_jsonOptions, cancellationToken) ?? [];
    }

    public async Task<Order> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        var response = await _httpClient.GetAsync($"{BasePath}/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<Order>(_jsonOptions, cancellationToken)
            ?? throw new TestApiException(response.StatusCode);
    }

    public async Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        var response = await _httpClient.PostAsJsonAsync(BasePath, order, _jsonOptions, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<Order>(_jsonOptions, cancellationToken)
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
