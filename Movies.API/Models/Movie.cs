namespace Movies.API.Models;
public sealed class Movie
{
    private Movie() { }

    public Movie(int id, string title, string genre, string rating,
                 DateTime releaseDate, string imageUrl, string owner)
    {
        Id = id;
        Title = title;
        Genre = genre;
        Rating = rating;
        ReleaseDate = releaseDate;
        ImageUrl = imageUrl;
        Owner = owner;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Genre { get; private set; } = string.Empty;
    public string Rating { get; private set; } = string.Empty;
    public DateTime ReleaseDate { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public string Owner { get; private set; } = string.Empty;

    public void Update(string title, string genre, string rating,
                       DateTime releaseDate, string imageUrl, string owner)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
        ReleaseDate = releaseDate;
        ImageUrl = imageUrl;
        Owner = owner;
    }
}