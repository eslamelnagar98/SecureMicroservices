namespace Movies.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
[Produces("application/json")]
[Tags("Movies")]
public class MoviesController(MoviesApiContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()
    {
        var items = await context.Movie
            .AsNoTracking()
            .OrderBy(m => m.Id)
            .ToListAsync();

        return items;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Movie>> GetMovie(int id)
    {
        var movie = await context.Movie
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        return movie is null ? NotFound() : movie;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, Movie updatedMovie)
    {
        if (id != updatedMovie.Id) return BadRequest();

        var existing = await context.Movie.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Update(
            updatedMovie.Title,
            updatedMovie.Genre,
            updatedMovie.Rating,
            updatedMovie.ReleaseDate,
            updatedMovie.ImageUrl,
            updatedMovie.Owner);

        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<Movie>> PostMovie(Movie movie)
    {
        context.Movie.Add(movie);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await context.Movie.FindAsync(id);
        if (movie is null) return NotFound();

        context.Movie.Remove(movie);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
