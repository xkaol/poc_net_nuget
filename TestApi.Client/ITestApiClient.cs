using TestApi.Client.Endpoints;

namespace TestApi.Client;

/// <summary>
/// Client for interacting with the Test API.
/// Register via <c>services.AddTestApiClient(...)</c> and inject this interface.
/// </summary>
public interface ITestApiClient
{
    /// <summary>
    /// Operations on the Users resource.
    /// </summary>
    IUsersEndpoint Users { get; }

    /// <summary>
    /// Operations on the Orders resource.
    /// </summary>
    IOrdersEndpoint Orders { get; }
}
