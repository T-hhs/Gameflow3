using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;



public static class GetKpiHandler
{
    public static async Task<IResult> GetKpiHandle(
        int id, gameflowDb db, CancellationToken cancellationToken)
    {
        var kpi = await db.Kpis
            .Where(kpi => kpi.Id == id)
            .Select(kpi => new GetKpiResponse(kpi.Id, kpi.Naam, kpi.Waarde))
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return kpi is null ? TypedResults.NotFound() : TypedResults.Ok(kpi);
    }
}
