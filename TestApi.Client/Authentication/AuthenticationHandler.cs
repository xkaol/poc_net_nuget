namespace TestApi.Client.Authentication;

/// <summary>
/// A delegating handler that applies authentication to every outgoing request
/// using the configured <see cref="IAuthenticationProvider"/>.
/// </summary>
internal sealed class AuthenticationHandler : DelegatingHandler
{
    private readonly IAuthenticationProvider _authenticationProvider;

    public AuthenticationHandler(IAuthenticationProvider authenticationProvider)
    {
        _authenticationProvider = authenticationProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        await _authenticationProvider.ApplyAsync(request, cancellationToken);
        return await base.SendAsync(request, cancellationToken);
    }
}
