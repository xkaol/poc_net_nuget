namespace TestApi.Client.Authentication;

/// <summary>
/// Strategy interface for applying authentication to outgoing HTTP requests.
/// Implement this to add new authentication methods.
/// </summary>
public interface IAuthenticationProvider
{
    /// <summary>
    /// Applies authentication credentials to the given HTTP request.
    /// </summary>
    Task ApplyAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}
