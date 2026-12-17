using backend.data;

namespace backend.features.ronde.endRonde;

public static class EndRondeEndpoint
{
    public static void MapEndRondeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/ronde/{id:int}/end", async (
            int id,
            gameflowDb db,
            CancellationToken cancellationToken) =>
        {
            return await EndRondeHandler.Handle(
                id,
                db,
                cancellationToken);
        })
        .RequireAuthorization("SpelleiderPolicy")
        .WithName("EndRonde")
        .WithTags("Rondes");
    }
}