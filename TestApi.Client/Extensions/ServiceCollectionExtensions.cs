using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TestApi.Client.Authentication;
using TestApi.Client.Configuration;

namespace TestApi.Client.Extensions;

/// <summary>
/// Extension methods for registering the TestApi client with the DI container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="ITestApiClient"/> and its dependencies with the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">A delegate to configure <see cref="TestApiClientOptions"/>.</param>
    /// <returns>The <see cref="IHttpClientBuilder"/> for further configuration (e.g., adding resilience policies).</returns>
    public static IHttpClientBuilder AddTestApiClient(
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

        var httpClientBuilder = services
            .AddHttpClient<ITestApiClient, TestApiClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<TestApiClientOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseUrl);
            })
            .AddHttpMessageHandler<AuthenticationHandler>();

        return httpClientBuilder;
    }
}
