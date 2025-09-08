namespace Movies.API.Features.Movies;
public sealed record MovieResponse(
    int Id,
    string Title,
    string Genre,
    decimal Rating,
    DateTime ReleaseDate,
    string? ImageUrl,
    string Owner
);

public sealed record MovieRequest(
    string Title,
    string Genre,
    decimal Rating,
    DateTime ReleaseDate,
    string? ImageUrl,
    string Owner
);