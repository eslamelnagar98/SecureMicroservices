namespace Movies.API.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiBasics(this IServiceCollection services)
    {
        services.AddControllers();
        return services;
    }

    public static IServiceCollection AddOpenApiDocument(this IServiceCollection services)
        => services.AddOpenApi();

    public static IServiceCollection AddMoviesDb(this IServiceCollection services)
    {
        services.AddDbContext<MoviesApiContext>(options =>
            options
                .UseInMemoryDatabase("Movies")
                .UseSeeding((context, _) =>
                {
                    MoviesSeed.Seed(context); 
                })
                .UseAsyncSeeding(async (context, _, ct) =>
                {
                    await MoviesSeed.SeedAsync(context, ct); 
                })
        );

        return services;
    }
}
