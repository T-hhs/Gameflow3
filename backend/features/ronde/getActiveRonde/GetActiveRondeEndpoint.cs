using backend.data;

namespace backend.features.ronde.getActiveRonde;

public static class GetActiveRondeEndpoint
{
    public static void MapGetActiveRondeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/ronde/game/{gameId:int}/active", async (
            int gameId,
            gameflowDb db,
            CancellationToken cancellationToken) =>
        {
            return await GetActiveRondeHandler.Handle(
                gameId,
                db,
                cancellationToken);
        })
        .RequireAuthorization("TeamPolicy")
        .WithName("GetActiveRonde")
        .WithTags("Rondes");
    }
}