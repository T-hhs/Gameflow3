using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;
using PortfolioBackend.Features.Blogs.GetBlogs;

public static class GetRanglijstHandler
{
    public static async Task<IResult> GetRanglijstHandle(
        int game, gameflowDb db, CancellationToken cancellationToken)
    {
        var gameCheck = await db.Games
            .FirstOrDefaultAsync(gameCheck => gameCheck.Id == game, cancellationToken);

        if (gameCheck is null)
        {
            return TypedResults.BadRequest("No such game found");
        }
        
        var ranglijst = await db.Teams
            .Where(team => team.game == game)
            .AsNoTracking()
            .OrderBy(team => team.Score)
            .Select(team => new GetRanglijstResponse(team.Id, team.Teamnaam, team.Score))
            .ToListAsync(cancellationToken);

        return TypedResults.Ok(ranglijst);
    }
}
