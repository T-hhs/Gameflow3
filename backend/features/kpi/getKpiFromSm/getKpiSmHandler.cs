using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;


public static class GetKpiSmHandler
{
    public static async Task<IResult> GetKpiSmHandle(
        int id, string name, gameflowDb db, CancellationToken cancellationToken)
    {
        var sm = await db.Supermarkt
            .FirstOrDefaultAsync(sm => sm.Id == id, cancellationToken);


        var kpi = await db.Kpis
            .Where(kpi => kpi.Supermarkt == id && kpi.Naam == name)
            .Select(kpi => new GetKpiSmResponse(kpi.Id, kpi.Waarde))
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return kpi is null ? TypedResults.NotFound() : TypedResults.Ok(kpi);
    }
}
