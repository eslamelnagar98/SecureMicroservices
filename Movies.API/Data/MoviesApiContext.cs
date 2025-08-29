namespace Movies.API.Data;
public class MoviesApiContext(DbContextOptions<MoviesApiContext> options) 
    : DbContext(options)
{
    public DbSet<Movie> Movie { get; set; } = default!;
}
