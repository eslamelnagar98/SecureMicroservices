namespace IdentityServer.Const;

/// <summary>
/// Centralized configuration for IdentityServer.
/// Defines clients, API scopes, identity resources, and test users.
/// In production, these should be persisted in a database or external store.
/// </summary>
public static class Config
{
    /// <summary>
    /// Defines the set of OAuth2/OpenID Connect clients that can request tokens from IdentityServer.
    /// Reads redirect URIs from configuration to avoid hardcoding.
    /// </summary>
    public static IEnumerable<Client> Clients(IConfiguration config) =>
    [
        new Client
        {
            ClientId = "movieClient",
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedScopes = { "movieAPI" }
        },
        new Client
        {
            ClientId = "movies_mvc_client",
            ClientName = "Movies MVC Web App",
            AllowedGrantTypes = GrantTypes.Hybrid,
            RequirePkce = false,
            AllowRememberConsent = false,
            RedirectUris = { config["IdentityServer:MvcClient:RedirectUri"]! },
            PostLogoutRedirectUris = { config["IdentityServer:MvcClient:PostLogoutRedirectUri"]! },
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedScopes =
            {
                IdentityServerConstants.StandardScopes.OpenId,
                IdentityServerConstants.StandardScopes.Profile,
                IdentityServerConstants.StandardScopes.Address,
                IdentityServerConstants.StandardScopes.Email,
                "movies.read", 
                "movies.write",
                "roles"
            }
        }
    ];

    /// <summary>
    /// Defines API scopes that represent protected resources.
    /// Clients can request access to one or more of these scopes.
    /// </summary>
    public static IEnumerable<ApiScope> ApiScopes =>
    [
       new ApiScope("movies.read", "Read access to Movies API"),
       new ApiScope("movies.write", "Write access to Movies API")
    ];

    /// <summary>
    /// Defines identity resources (user-related data) available to clients.
    /// Includes standard OpenID Connect scopes and a custom "roles" scope.
    /// </summary>
    public static IEnumerable<IdentityResource> IdentityResources =>
    [
        new IdentityResources.OpenId(),
        new IdentityResources.Profile(),
        new IdentityResources.Address(),
        new IdentityResources.Email(),
        new IdentityResource("roles", "Your role(s)", ["role"])
    ];

    /// <summary>
    /// Provides a list of in-memory test users for development/demo purposes.
    /// In production, replace with ASP.NET Identity or a custom user store.
    /// </summary>
    public static List<TestUser> TestUsers =>
    [
        new TestUser
        {
            SubjectId = "5BE86359-073C-434B-AD2D-A3932222DABE",
            Username = "Islam",
            Password = "swn",
            Claims =
            {
                new Claim(JwtClaimTypes.GivenName, "Islam"),
                new Claim(JwtClaimTypes.FamilyName, "El-Naggar"),
                new Claim(JwtClaimTypes.Role, "admin")
            }
        }
    ];
}
