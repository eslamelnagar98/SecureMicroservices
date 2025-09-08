namespace Movies.Client.HttpHandlers;

/// <summary>
/// DelegatingHandler that attaches the current user's access token
/// (from the OpenID Connect authentication session) to outgoing requests.
/// </summary>
public sealed class UserAccessTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var httpContext = httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException(
                "No active HttpContext available. UserAccessTokenHandler requires a valid request context.");

        var accessToken = await httpContext.GetTokenAsync(OpenIdConnectParameterNames.AccessToken);

        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
