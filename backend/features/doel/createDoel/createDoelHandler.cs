using Microsoft.EntityFrameworkCore;
using backend.data;

public static class CreateDoelHandler
{
    public static async Task<IResult> CreateDoelHandle(
        CreateDoelRequest request, gameflowDb db, CancellationToken cancellationToken)
    {
        var doel = new Doel { Naam = request.Naam, Beschrijving = request.Beschrijving, Supermarkt = request.supermarkt};

        var sm = await db.Supermarkt
            .FirstOrDefaultAsync(sm => sm.Id == request.supermarkt, cancellationToken);

        if (sm is null)
        {
            return TypedResults.BadRequest("No such supermarkt found");
        }
        
        db.Doelen.Add(doel);
        await db.SaveChangesAsync(cancellationToken);

        var response = new CreateDoelResponse(doel.Id, doel.Naam);
        
        return TypedResults.CreatedAtRoute(
            response,
            routeName: "GetDoel",
            routeValues: new { id = doel.Id });
    }
}
