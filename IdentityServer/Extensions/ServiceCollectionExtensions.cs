namespace IdentityServer.Extensions;
/// <summary>
/// Extension methods for registering application services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers IdentityServer and Razor Pages for UI.
    /// </summary>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddIdentityServerConfig(configuration);
        services.AddRazorPages();

        return services;
    }
}
