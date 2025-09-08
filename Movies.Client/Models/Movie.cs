namespace Movies.Client.Models;
public sealed class Movie
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public string Rating { get; init; } = string.Empty;
    public DateTime ReleaseDate { get; init; }
    public string ImageUrl { get; init; } = string.Empty;
    public string Owner { get; init; } = string.Empty;
}
