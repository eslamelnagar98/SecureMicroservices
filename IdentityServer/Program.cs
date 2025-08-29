var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityServerConfig(builder.Configuration);

var app = builder.Build();

app.UseRouting();
app.UseIdentityServer();

app.MapGet("/", () => Results.Ok("IdentityServer is running..."));

await app.RunAsync();
