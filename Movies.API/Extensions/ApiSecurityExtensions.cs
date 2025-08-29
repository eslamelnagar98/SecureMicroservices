namespace Movies.API.Extensions;
public static class ApiSecurityExtensions
{
    public static IServiceCollection AddApiSecurity(this IServiceCollection services, IConfiguration config)
    {
        services
            .AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.Authority = config["IdentityServer:Authority"];
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = false,
                    ValidIssuer = config["IdentityServer:Authority"]
                };
            });

        var authBuilder = services.AddAuthorizationBuilder();

        authBuilder.AddPolicy("ClientIdPolicy", policy =>
            policy.RequireClaim("client_id", "movieClient", "movies_mvc_client"));

        return services;
    }

    public static WebApplication UseApiSecurity(this WebApplication app)
    {
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        return app;
    }
}
