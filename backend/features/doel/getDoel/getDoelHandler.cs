using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;



public static class GetDoelHandler
{
    public static async Task<IResult> GetDoelHandle(
        int id, gameflowDb db, CancellationToken cancellationToken)
    {
        var doel = await db.Doelen
            .Where(doel => doel.Id == id)
            .Select(doel => new GetDoelResponse(doel.Id, doel.Naam))
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        return doel is null ? TypedResults.NotFound() : TypedResults.Ok(doel);
    }
}
