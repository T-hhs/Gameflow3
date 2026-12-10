using System.Data;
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

        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        var team = await db.Teams
            .Where(team =>
                team.Groepscode == request.Groepscode &&
                team.Teamnaam == request.Teamnaam)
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

        var game = await db.Games
            .Where(game => game.Id == team.game)
            .Select(game => new
            {
                game.MaxTeamgrootte
            })
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);

        if (game is null)
        {
            return TypedResults.Conflict(
                "Voor dit team zijn geen spelinstellingen gevonden.");
        }

        var currentMemberCount = await db.TeamMemberships
            .CountAsync(membership => membership.TeamId == team.Id, cancellationToken);
        if (currentMemberCount >= game.MaxTeamgrootte)
        {
            return TypedResults.Conflict(
                "Dit team heeft het maximumaantal leden bereikt.");
        }

        db.TeamMemberships.Add(new backend.model.TeamMembership
        {
            TeamId = team.Id,
            IdentityUserId = identityUserId
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return TypedResults.Ok(
            new TeamLoginResponse(team.Groepscode, team.Teamnaam, team.game));
    }
}
