using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;


public static class UpdateKpiHandler
{
    public static async Task<IResult> UpdateKpiHandle(
        UpdateKpiRequest request, gameflowDb db, CancellationToken cancellationToken)
    {
        var sm = await db.Supermarkt
            .FirstOrDefaultAsync(sm => sm.Id == request.Supermarkt, cancellationToken);

        if (sm is null)
        {
            return TypedResults.BadRequest("Supermarkt bestaat niet");
        }


        var kpi = await db.Kpis
            .FirstOrDefaultAsync(kpi => kpi.Supermarkt == request.Supermarkt && kpi.Naam == request.Naam, cancellationToken);

        if (kpi is null)
        {
            return TypedResults.NotFound();
        }

        kpi.Waarde = request.NieuweWaarde;

        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(new GetKpiSmResponse(kpi.Id, kpi.Waarde));
    }
}
