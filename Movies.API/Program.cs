var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiBasics()
    .AddMoviesDb()
    .AddOpenApiDocument();

var app = builder.Build();

app.UseApiBasics()
   .MapApi();

await app.EnsureDbCreatedAsync();

await app.RunAsync();
