namespace Movies.Client.Extensions;
public static class AuthenticationExtensions
{
    /// <summary>
    /// Adds cookie + OpenID Connect authentication for the Movies MVC client.
    /// </summary>
    public static IServiceCollection AddAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
        })
            .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
            {
                options.Authority = configuration["IdentityServer:Authority"]
                    ?? "https://localhost:5005";

                options.ClientId = configuration["IdentityServer:MvcClient:ClientId"]
                    ?? "movies_mvc_client";
                options.ClientSecret = configuration["IdentityServer:MvcClient:ClientSecret"]
                    ?? "secret";

                options.ResponseType = "code id_token"; 

                options.Scope.Add("address");
                options.Scope.Add("email");
                options.Scope.Add("roles");
                options.Scope.Add("movieAPI");

                options.ClaimActions.DeleteClaim("sid");
                options.ClaimActions.DeleteClaim("idp");
                options.ClaimActions.DeleteClaim("s_hash");
                options.ClaimActions.DeleteClaim("auth_time");
                options.ClaimActions.MapUniqueJsonKey("role", "role");

                options.SaveTokens = true;
                options.GetClaimsFromUserInfoEndpoint = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = JwtClaimTypes.GivenName,
                    RoleClaimType = JwtClaimTypes.Role
                };
            });

        services.AddAuthorization();

        return services;
    }
}
