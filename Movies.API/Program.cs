var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiBasics()
    .AddMoviesDb()
    .AddOpenApiDocument()
    .AddApiSecurity(builder.Configuration);

var app = builder.Build();

app.UseApiBasics()
   .UseApiSecurity()
   .MapApi();

await app.EnsureDbCreatedAsync();

await app.RunAsync();
