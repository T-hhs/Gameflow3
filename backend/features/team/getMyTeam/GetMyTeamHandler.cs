using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using backend.data;

public static class GetMyTeamHandler
{
    public static async Task<IResult> GetMyTeamHandle(
        ClaimsPrincipal principal,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        var identityUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (identityUserId is null)
        {
            return TypedResults.Unauthorized();
        }

        var team = await (
            from membership in db.TeamMemberships
            join currentTeam in db.Teams on membership.TeamId equals currentTeam.Id
            where membership.IdentityUserId == identityUserId
            select new GetMyTeamResponse(currentTeam.Teamnaam, currentTeam.game)
        )
        .AsNoTracking()
        .SingleOrDefaultAsync(cancellationToken);

        return team is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(team);
    }
}
