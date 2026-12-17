using Microsoft.EntityFrameworkCore;
using backend.data;

public static class CreateKpiHandler
{
    public static async Task<IResult> CreateKpiHandle(
        CreateKpiRequest request, gameflowDb db, CancellationToken cancellationToken)
    {
        var kpi = new KPI { Naam = request.Naam, Beschrijving = request.Beschrijving, Supermarkt = request.supermarkt, Waarde = request.Waarde};

        var sm = await db.Supermarkt
            .FirstOrDefaultAsync(sm => sm.Id == request.supermarkt, cancellationToken);

        if (sm is null)
        {
            return TypedResults.BadRequest("No such supermarkt found");
        }
        
        db.Kpis.Add(kpi);
        await db.SaveChangesAsync(cancellationToken);

        var response = new CreateKpiResponse(kpi.Id, kpi.Naam, kpi.Waarde);
        
        return TypedResults.CreatedAtRoute(
            response,
            routeName: "GetKPI",
            routeValues: new { id = kpi.Id });
    }
}
