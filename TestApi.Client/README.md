# TestApi.Client

A .NET client library for the [Test.com](https://test.com) API.

## Installation

```shell
dotnet add package TestApi.Client
```

## Quick Start

Register the clients in your `Program.cs`:

```csharp
builder.Services.AddTestApiClient(options =>
{
    options.BaseUrl = "https://api.test.com";
    options.ClientCredentials = new ClientCredentialsOptions
    {
        ClientId = "your-client-id",
        ClientSecret = "your-client-secret",
        TokenEndpoint = "https://test.com/oauth/token"
    };
});
```

Then inject the specific client you need:

```csharp
public class UserService(IUsersClient usersClient)
{
    public async Task<User> GetUserAsync(string id)
        => await usersClient.GetByIdAsync(id);
}

public class OrderService(IOrdersClient ordersClient)
{
    public async Task<IReadOnlyList<Order>> GetOrdersAsync()
        => await ordersClient.GetAllAsync();
}
```

## Available Clients

| Interface | Description |
|---|---|
| `IUsersClient` | CRUD operations on Users |
| `IOrdersClient` | CRUD operations on Orders |

## Features

- **Dependency Injection** — first-class support via `IServiceCollection`
- **Individual typed HTTP clients** — each endpoint group gets its own `HttpClient` via `IHttpClientFactory`
- **Extensible authentication** — ships with OAuth2 client credentials; add your own via `IAuthenticationProvider`
- **Automatic token management** — tokens are cached and refreshed before expiry
- **Structured error handling** — API errors are parsed into `TestApiException` with status code and error details

## License

MIT
