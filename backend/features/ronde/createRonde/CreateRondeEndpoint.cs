using backend.data;

using backend.features.ronde.createRonde;

public static class CreateRondeEndpoint
{
    public static void MapCreateRondeEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/ronde/create", async (
            CreateRondeRequest request,
            gameflowDb db,
            CancellationToken cancellationToken) =>
        {
            return await CreateRondeHandler.Handle(
                request,
                db,
                cancellationToken);
        })
        .RequireAuthorization("SpelleiderPolicy")
        .WithName("CreateRonde")
        .WithTags("Rondes");
    }
}