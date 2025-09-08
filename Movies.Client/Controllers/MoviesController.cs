namespace Movies.Client.Controllers;
[Authorize]
[SuppressMessage("Style", "S6967", Justification = "ModelState only relevant in POST actions")]

public sealed class MoviesController(IMovieApiService movieApiService) : Controller
{
    public async Task<IActionResult> Index()
    {
        await LogTokenAndClaims();
        var movies = await movieApiService.GetMovies();
        return View(movies);
    }

    [Authorize(Roles = "admin")]
    public async Task<IActionResult> OnlyAdmin()
    {
        var userInfo = await movieApiService.GetUserInfo();
        return View(userInfo);
    }

    public Task<IActionResult> Details(int id) =>
        RenderMovieViewAsync(id, nameof(Details));

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Title,Genre,ReleaseDate,Owner")] Movie movie)
    {
        if (!ModelState.IsValid) return View(movie);

        await movieApiService.CreateMovie(movie);
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Edit(int id) =>
        RenderMovieViewAsync(id, nameof(Edit));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ReleaseDate,Owner")] Movie movie)
    {
        if (!ModelState.IsValid) return View(movie);
        if (id != movie.Id) return NotFound();

        await movieApiService.UpdateMovie(movie);
        return RedirectToAction(nameof(Index));
    }

    public Task<IActionResult> Delete(int id) =>
        RenderMovieViewAsync(id, nameof(Delete));

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!ModelState.IsValid) return View();

        await movieApiService.DeleteMovie(id);
        return RedirectToAction(nameof(Index));
    }

    public async Task Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignOutAsync(OpenIdConnectDefaults.AuthenticationScheme);
    }

    private async Task<IActionResult> RenderMovieViewAsync(int id, string viewName)
    {
        var movie = await movieApiService.GetMovie(id.ToString());
        return movie is null ? NotFound() : View(viewName, movie);
    }

    private async Task LogTokenAndClaims()
    {
        var identityToken = await HttpContext.GetTokenAsync(OpenIdConnectParameterNames.IdToken);
        Debug.WriteLine($"Identity token: {identityToken}");

        foreach (var claim in User.Claims)
        {
            Debug.WriteLine($"Claim type: {claim.Type} - Claim value: {claim.Value}");
        }
    }
}
