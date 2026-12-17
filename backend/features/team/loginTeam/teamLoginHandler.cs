using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using backend.data;



public static class TeamLoginHandler
{
    public static async Task<IResult> TeamLoginHandle(
        LoginRequest request,
        ClaimsPrincipal principal,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        var identityUserId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (identityUserId is null)
        {
            return TypedResults.Unauthorized();
        }

        var team = await db.Teams
            .Where(team => team.Groepscode == request.Groepscode && team.Teamnaam==request.Teamnaam)
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken);

        if (team is null)
        {
            return TypedResults.NotFound();
        }

        var existingMembership = await db.TeamMemberships
            .AsNoTracking()
            .SingleOrDefaultAsync(
                membership => membership.IdentityUserId == identityUserId,
                cancellationToken);

        if (existingMembership is not null)
        {
            if (existingMembership.TeamId != team.Id)
            {
                return TypedResults.Conflict(
                    "Dit account is al aan een ander team gekoppeld.");
            }

            return TypedResults.Ok(
                new TeamLoginResponse(team.Groepscode, team.Teamnaam, team.game));
        }

        db.TeamMemberships.Add(new backend.model.TeamMembership
        {
            TeamId = team.Id,
            IdentityUserId = identityUserId
        });
        await db.SaveChangesAsync(cancellationToken);

        return TypedResults.Ok(
            new TeamLoginResponse(team.Groepscode, team.Teamnaam, team.game));
    }
}
