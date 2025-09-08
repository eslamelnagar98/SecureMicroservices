var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddDatabase(builder.Configuration)
    .AddMvcControllers()
    .AddAuthenticationAndAuthorization(builder.Configuration)
    .AddHttpContextAccessor()
    .AddTransient<UserAccessTokenHandler>()
    .AddResilientHttpClient<UserAccessTokenHandler>(
            builder.Configuration, "MovieAPIClient", "MovieApi:BaseUrl")
    .AddResilientHttpClient(
            builder.Configuration, "IDPClient", "IDPClient:BaseUrl")
    .AddScoped<IMovieApiService, MovieApiService>();

var app = builder.Build();

app.ConfigureMiddleware()
   .ConfigureEndpoints();

await app.RunAsync();
