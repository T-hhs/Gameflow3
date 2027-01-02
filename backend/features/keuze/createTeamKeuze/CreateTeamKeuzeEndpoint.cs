using System.Security.Claims;
using backend.data;

namespace backend.features.keuze.createTeamKeuze;

public static class CreateTeamkeuzeEndpoint
{
    public static void MapCreateTeamKeuzeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/teamkeuze/create", async (
            CreateTeamKeuzeRequest request,
            ClaimsPrincipal user,
            gameflowDb db,
            CancellationToken cancellationToken) =>
        {
            return await CreateTeamKeuzeHandler.Handle(
                request,
                user,
                db,
                cancellationToken);
        })
        .RequireAuthorization(policy =>
        policy.RequireRole("Team"))
        .WithName("CreateTeamKeuze")
        .WithTags("TeamKeuzes");
    }
}