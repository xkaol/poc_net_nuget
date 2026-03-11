using System.Text.Json;
using TestApi.Client.Endpoints;

namespace TestApi.Client;

internal sealed class TestApiClient : ITestApiClient
{
    private static readonly JsonSerializerOptions DefaultJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public TestApiClient(HttpClient httpClient)
    {
        Users = new UsersEndpoint(httpClient, DefaultJsonOptions);
        Orders = new OrdersEndpoint(httpClient, DefaultJsonOptions);
    }

    public IUsersEndpoint Users { get; }

    public IOrdersEndpoint Orders { get; }
}
