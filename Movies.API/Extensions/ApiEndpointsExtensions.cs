namespace Movies.API.Extensions;
public static class ApiEndpoints
{
    public static IEndpointRouteBuilder MapApi(this IEndpointRouteBuilder app)
    {
        app.MapMoviesEndpoints();
        app.MapIdentityEndpoints();
        return app;
    }
}
