namespace Movies.API.Data;
public static class MoviesSeed
{
    public static void Seed(DbContext context)
    {
        var set = context.Set<Movie>();
        if (set.Any()) return;

        set.AddRange(CreateMovies());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken ct)
    {
        var set = context.Set<Movie>();

        if (await set.AnyAsync(ct)) return;

        await set.AddRangeAsync(CreateMovies(), ct);
        await context.SaveChangesAsync(ct);
    }

    private static List<Movie> CreateMovies() =>
    [
        new Movie(1, "The Shawshank Redemption", "Drama", "9.3", Utc(1994, 5, 5), "images/src", "alice"),
        new Movie(2, "The Godfather", "Crime", "9.2", Utc(1972, 5, 5), "images/src", "alice"),
        new Movie(3, "The Dark Knight", "Action", "9.1", Utc(2008, 5, 5), "images/src", "bob"),
        new Movie(4, "12 Angry Men", "Crime", "8.9", Utc(1957, 5, 5), "images/src", "bob"),
        new Movie(5, "Schindler's List", "Biography", "8.9", Utc(1993, 5, 5), "images/src", "alice"),
        new Movie(6, "Pulp Fiction", "Drama", "8.9", Utc(1994, 5, 5), "images/src", "alice"),
        new Movie(7, "Fight Club", "Drama", "8.8", Utc(1999, 5, 5), "images/src", "bob"),
        new Movie(8, "Forrest Gump", "Romance", "8.8", Utc(1994, 5, 5), "images/src", "bob")
    ];

    private static DateTime Utc(int year, int month, int day) =>
        new(year, month, day, 0, 0, 0, DateTimeKind.Utc);
}
