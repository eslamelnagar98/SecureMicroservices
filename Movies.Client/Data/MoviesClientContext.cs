namespace Movies.Client.Data;
public class MoviesClientContext(DbContextOptions<MoviesClientContext> options) : DbContext(options)
{
    public DbSet<Movie> Movie { get; set; } = default!;
}
