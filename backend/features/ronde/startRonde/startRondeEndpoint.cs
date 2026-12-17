using backend.data;

namespace backend.features.ronde.startRonde;

public static class StartRondeEndpoint
{
    public static void MapStartRondeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/ronde/{id:int}/start", async (
            int id,
            gameflowDb db,
            CancellationToken cancellationToken) =>
        {
            return await startRondeHandler.Handle(
                id,
                db,
                cancellationToken);
        })
        .RequireAuthorization("SpelleiderPolicy")
        .WithName("StartRonde")
        .WithTags("Rondes");
    }
}