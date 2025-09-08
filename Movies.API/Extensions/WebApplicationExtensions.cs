namespace Movies.API.Extensions;
public static class WebApplicationExtensions
{
    public static WebApplication UseApiBasics(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
            app.MapOpenApi();

        app.UseHttpsRedirection();

        return app;
    }

    public static async Task<WebApplication> EnsureDbCreatedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MoviesApiContext>();
        await db.Database.EnsureCreatedAsync();
        return app;
    }
}
