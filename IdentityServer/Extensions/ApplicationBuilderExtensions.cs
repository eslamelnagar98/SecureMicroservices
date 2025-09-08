namespace IdentityServer.Extensions;
/// <summary>
/// Extension methods for configuring the application request pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configures middleware for IdentityServer and static files.
    /// </summary>
    public static WebApplication UseApplicationPipeline(
        this WebApplication app,
        IHostEnvironment env)
    {
        if (!env.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseIdentityServer();
        app.UseAuthorization();
        return app;
    }

    /// <summary>
    /// Configures endpoints for Razor Pages and test endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapApplicationEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapRazorPages();
        return endpoints;
    }
}