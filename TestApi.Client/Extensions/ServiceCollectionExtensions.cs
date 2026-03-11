using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TestApi.Client.Authentication;
using TestApi.Client.Configuration;
using TestApi.Client.Endpoints;

namespace TestApi.Client.Extensions;

/// <summary>
/// Extension methods for registering the TestApi clients with the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all TestApi clients (<see cref="IUsersClient"/>, <see cref="IOrdersClient"/>)
    /// and their dependencies with the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">A delegate to configure <see cref="TestApiClientOptions"/>.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddTestApiClient(
        this IServiceCollection services,
        Action<TestApiClientOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);

        // Register authentication provider based on configured options.
        // Additional providers can be registered here as new auth methods are added.
        services.AddTransient<IAuthenticationProvider>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<TestApiClientOptions>>();

            if (options.Value.ClientCredentials is not null)
            {
                return new ClientCredentialsProvider(
                    sp.GetRequiredService<IHttpClientFactory>(),
                    options);
            }

            throw new InvalidOperationException(
                "No authentication method configured. Set ClientCredentials on TestApiClientOptions.");
        });

        services.AddTransient<AuthenticationHandler>();

        services
            .AddHttpClient<IUsersClient, UsersClient>(ConfigureHttpClient)
            .AddHttpMessageHandler<AuthenticationHandler>();

        services
            .AddHttpClient<IOrdersClient, OrdersClient>(ConfigureHttpClient)
            .AddHttpMessageHandler<AuthenticationHandler>();

        return services;
    }

    private static void ConfigureHttpClient(IServiceProvider sp, HttpClient client)
    {
        var options = sp.GetRequiredService<IOptions<TestApiClientOptions>>();
        client.BaseAddress = new Uri(options.Value.BaseUrl);
    }
}
