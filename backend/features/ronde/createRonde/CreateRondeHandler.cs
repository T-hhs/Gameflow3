using backend.data;
using backend.model;
using Microsoft.EntityFrameworkCore;

namespace backend.features.ronde.createRonde;

public static class CreateRondeHandler
{
    public static async Task<IResult> Handle(
        CreateRondeRequest request,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        // Controleren of het spel bestaat
        var gameExists = await db.Games.AnyAsync(
            game => game.Id == request.GameId,
            cancellationToken);

        if (!gameExists)
        {
            return Results.NotFound("Het spel bestaat niet.");
        }

        // Invoer controleren
        if (request.RondeNummer <= 0 || request.Tijdsduur <= 0)
        {
            return Results.BadRequest(
                "Rondenummer en tijdsduur moeten groter zijn dan 0.");
        }

        string[] seizoenen =
        {
            "Zomer", "Herfst", "Winter", "Lente"
        };

        if (!seizoenen.Contains(request.Seizoen))
        {
            return Results.BadRequest("Ongeldig seizoen.");
        }

        // Controleren of het rondenummer al bestaat
        var rondeExists = await db.Rondes.AnyAsync(
            ronde => ronde.GameId == request.GameId &&
                     ronde.RondeNummer == request.RondeNummer,
            cancellationToken);

        if (rondeExists)
        {
            return Results.Conflict(
                "Dit rondenummer bestaat al binnen het spel.");
        }

        // Nieuwe ronde aanmaken
        var ronde = new Ronde
        {
            GameId = request.GameId,
            RondeNummer = request.RondeNummer,
            Seizoen = request.Seizoen,
            Tijdsduur = request.Tijdsduur,
            Status = "Gepland",
            StartTijd = null,
            EindTijd = null
        };

        db.Rondes.Add(ronde);

        await db.SaveChangesAsync(cancellationToken);

        return Results.Created(
            $"/ronde/{ronde.Id}",
            new
            {
                ronde.Id,
                ronde.GameId,
                ronde.RondeNummer,
                ronde.Seizoen,
                ronde.Tijdsduur,
                ronde.Status
            });
    }
}