# TestApi.Client

A .NET client library for the [Test.com](https://test.com) API.

## Installation

```shell
dotnet add package TestApi.Client
```

## Quick Start

Register the client in your `Program.cs`:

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

Then inject `ITestApiClient` wherever you need it:

```csharp
public class MyService(ITestApiClient client)
{
    public async Task<User> GetUserAsync(string id)
        => await client.Users.GetByIdAsync(id);

    public async Task<IReadOnlyList<Order>> GetOrdersAsync()
        => await client.Orders.GetAllAsync();
}
```

## Features

- **Dependency Injection** — first-class support via `IServiceCollection`
- **Typed HTTP client** — uses `IHttpClientFactory` for proper `HttpClient` lifecycle management
- **Extensible authentication** — ships with OAuth2 client credentials; add your own via `IAuthenticationProvider`
- **Automatic token management** — tokens are cached and refreshed before expiry
- **Structured error handling** — API errors are parsed into `TestApiException` with status code and error details

## License

MIT
