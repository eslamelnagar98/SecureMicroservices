namespace Movies.Client.ApiServices;
public class MovieApiService(
    IHttpClientFactory httpClientFactory,
    IHttpContextAccessor httpContextAccessor)
    : IMovieApiService
{
    private const string _movieApiClientName = "MovieAPIClient";
    private const string _idpClientName = "IDPClient";
    private const string _moviesEndpoint = "/api/movies";

    private HttpClient CreateMovieApiClient() =>
        httpClientFactory.CreateClient(_movieApiClientName);

    public async Task<IEnumerable<Movie>> GetMovies()
    {
        var httpClient = CreateMovieApiClient();

        var response = await httpClient.GetAsync(_moviesEndpoint);
        return await ReadJsonOrThrow<List<Movie>>(response, "Failed to fetch movies");
    }

    public async Task<Movie> GetMovie(string id)
    {
        var httpClient = CreateMovieApiClient();

        var response = await httpClient.GetAsync($"{_moviesEndpoint}/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return new();

        return await ReadJsonOrThrow<Movie>(response, $"Movie with id {id} not found");
    }

    public async Task<Movie> CreateMovie(Movie movie)
    {
        var httpClient = CreateMovieApiClient();

        var response = await httpClient.PostAsJsonAsync(_moviesEndpoint, movie);
        return await ReadJsonOrThrow<Movie>(response, "Failed to create movie");
    }

    public async Task<Movie> UpdateMovie(Movie movie)
    {
        var httpClient = CreateMovieApiClient();

        var response = await httpClient.PutAsJsonAsync($"{_moviesEndpoint}/{movie.Id}", movie);
        return await ReadJsonOrThrow<Movie>(response, "Failed to update movie");
    }

    public async Task DeleteMovie(int id)
    {
        var httpClient = CreateMovieApiClient();

        var response = await httpClient.DeleteAsync($"{_moviesEndpoint}/{id}");
        response.EnsureSuccessStatusCode();
    }

    public async Task<UserInfoViewModel> GetUserInfo()
    {
        var idpClient = httpClientFactory.CreateClient(_idpClientName);

        // 1. Discover endpoints
        var disco = await idpClient.GetDiscoveryDocumentAsync();
        if (disco.IsError)
        {
            throw new HttpRequestException($"Discovery failed: {disco.Error}");
        }

        var accessToken = await httpContextAccessor.HttpContext!
            .GetTokenAsync(OpenIdConnectParameterNames.AccessToken);

        if (string.IsNullOrWhiteSpace(accessToken))
        {
            throw new InvalidOperationException("Access token is missing. Ensure the user is logged in.");
        }

        var userInfoResponse = await idpClient.GetUserInfoAsync(new UserInfoRequest
        {
            Address = disco.UserInfoEndpoint,
            Token = accessToken
        });

        if (userInfoResponse.IsError)
        {
            throw new HttpRequestException($"UserInfo request failed: {userInfoResponse.Error}");
        }

        var claims = userInfoResponse.Claims.ToDictionary(c => c.Type, c => c.Value);

        return new UserInfoViewModel(claims);
    }

    private static async Task<T> ReadJsonOrThrow<T>(HttpResponseMessage response, string errorMessage)
    {
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<T>();
        return result ?? throw new InvalidOperationException(errorMessage);
    }

}
