namespace IdentityServer.Extensions;
public static class IdentityServerExtensions
{
    public static IServiceCollection AddIdentityServerConfig(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityServer()
            .AddInMemoryClients(Config.Clients(configuration))
            .AddInMemoryApiScopes(Config.ApiScopes)
            .AddInMemoryIdentityResources(Config.IdentityResources)
            .AddTestUsers(Config.TestUsers)
            .AddDeveloperSigningCredential();

        return services;
    }
}
