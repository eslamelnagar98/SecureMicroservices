namespace Movies.API.Features.Movies;
public static class MoviesEndpoints
{
    public static IEndpointRouteBuilder MapMoviesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/movies")
               .WithTags("Movies");

        group.MapGet("/", async (MoviesApiContext db) =>
        {
            var items = await db.Movie
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .ToListAsync();

            return Results.Ok(items);
        })
        .WithName("GetMovies")
        .Produces<IEnumerable<Movie>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (int id, MoviesApiContext db) =>
        {
            var movie = await db.Movie
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            return movie is null ? Results.NotFound() : Results.Ok(movie);
        })
        .WithName("GetMovie")
        .Produces<Movie>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async (Movie movie, MoviesApiContext db) =>
        {
            db.Movie.Add(movie);
            await db.SaveChangesAsync();

            return Results.CreatedAtRoute("GetMovie", new { id = movie.Id }, movie);
        })
        .WithName("PostMovie")
        .Accepts<Movie>("application/json")
        .Produces<Movie>(StatusCodes.Status201Created);

        group.MapPut("/{id:int}", async (int id, Movie updated, MoviesApiContext db) =>
        {
            if (id != updated.Id) return Results.BadRequest();

            var existing = await db.Movie.FindAsync(id);
            if (existing is null) return Results.NotFound();

            existing.Update(
                updated.Title,
                updated.Genre,
                updated.Rating,
                updated.ReleaseDate,
                updated.ImageUrl,
                updated.Owner);

            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithName("PutMovie")
        .Accepts<Movie>("application/json")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", async (int id, MoviesApiContext db) =>
        {
            var movie = await db.Movie.FindAsync(id);
            if (movie is null) return Results.NotFound();

            db.Movie.Remove(movie);
            await db.SaveChangesAsync();
            return Results.NoContent();
        })
        .WithName("DeleteMovie")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
