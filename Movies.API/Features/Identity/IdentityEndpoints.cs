namespace Movies.API.Features.Identity;
public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/identity")
                       .RequireAuthorization()
                       .WithTags("Identity");

        group.MapGet("/", (ClaimsPrincipal user) =>
        {
            var claims = user.Claims
                             .Select(c => new ClaimResponse(c.Type, c.Value))
                             .ToList();

            return Results.Ok(claims);
        })
        .WithName("GetIdentity")
        .Produces<IEnumerable<ClaimResponse>>(StatusCodes.Status200OK);

        return app;
    }
}
