using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;



public static class GetDoelenHandler
{
    public static async Task<IResult> GetDoelenHandle(
        int supermarkt, gameflowDb db, CancellationToken cancellationToken)
    {
        var doelen = await db.Doelen
            .Where(doel => doel.Supermarkt == supermarkt)
            .Select(doel => new GetDoelenResponse(doel.Id, doel.Naam))
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(doelen);
    }
}
