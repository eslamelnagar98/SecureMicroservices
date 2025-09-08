namespace ApiGateway.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseApiGateway(this WebApplication app)
    {
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapReverseProxy();
        return app;
    }
}
