using System.Security.Claims;
using backend.data;
using backend.model;
using Microsoft.EntityFrameworkCore;

namespace backend.features.keuze.createTeamKeuze;

public static class CreateTeamKeuzeHandler
{
    public static async Task<IResult> Handle(
        CreateTeamKeuzeRequest request,
        ClaimsPrincipal user,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        // Controleer de ingelogde gebruiker
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Results.Unauthorized();
        }

        // Zoek het team van de gebruiker
        var membership = await db.TeamMemberships
            .FirstOrDefaultAsync(
                m => m.IdentityUserId == userId,
                cancellationToken);

        if (membership is null)
        {
            return Results.BadRequest(
                "Je bent nog niet gekoppeld aan een team.");
        }

        // Zoek het team
        var team = await db.Teams
            .FirstOrDefaultAsync(
                t => t.Id == membership.TeamId,
                cancellationToken);

        if (team is null)
        {
            return Results.NotFound("Team bestaat niet.");
        }

        // Zoek de ronde
        var ronde = await db.Rondes
            .FirstOrDefaultAsync(
                r => r.Id == request.RondeId,
                cancellationToken);

        if (ronde is null)
        {
            return Results.NotFound("Ronde bestaat niet.");
        }

        // Alleen keuzes tijdens actieve rondes
        if (ronde.Status != "Actief")
        {
            return Results.Conflict(
                "Je kunt alleen keuzes maken tijdens een actieve ronde.");
        }

        // Controleer of het team bij hetzelfde spel hoort
        if (team.game != ronde.GameId)
        {
            return Results.Forbid();
        }

        // Controleer of de keuze bestaat
        var keuzeExists = await db.Keuzes.AnyAsync(
            k => k.Id == request.KeuzeId,
            cancellationToken);

        if (!keuzeExists)
        {
            return Results.NotFound("Keuze bestaat niet.");
        }

        // Sla de gemaakte keuze op
        var teamKeuze = new TeamKeuze
        {
            TeamId = team.Id,
            RondeId = ronde.Id,
            KeuzeId = request.KeuzeId,
            GemaaktOp = DateTime.UtcNow
        };

        db.TeamKeuzes.Add(teamKeuze);

        await db.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/teamkeuze/{teamKeuze.Id}",
            new
            {
                teamKeuze.Id,
                teamKeuze.TeamId,
                teamKeuze.RondeId,
                teamKeuze.KeuzeId,
                teamKeuze.GemaaktOp
            });
    }
}