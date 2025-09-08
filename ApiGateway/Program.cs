var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiGatewayServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

app.UseApiGateway();

app.MapGet("/", () => "API Gateway running on YARP & .NET 9 🚀");

await app.RunAsync();
