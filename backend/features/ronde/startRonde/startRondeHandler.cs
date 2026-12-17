using backend.data;
using Microsoft.EntityFrameworkCore;

namespace backend.features.ronde.startRonde;

public static class startRondeHandler
{
    public static async Task<IResult> Handle(
        int id,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        //Zoek de ronde
        var ronde = await db.Rondes
        .FirstOrDefaultAsync( 
            r => r.Id == id,
            cancellationToken);
        
        if (ronde is null)
        {
            return Results.NotFound("Ronde bestaat niet.");
        }

        //Controleer of er al een actieve ronde bestaat
        var actieveRondeBestaat = await db.Rondes.AnyAsync(
            r => r.GameId == ronde.GameId && r.Status == "Actief", cancellationToken);
        
        if (actieveRondeBestaat)
        {
            return Results.Conflict("Er is al een actieve ronde binnen het spel.");
        }

        //Start de ronde
        ronde.Status = "Actief";
        ronde.StartTijd = DateTime.UtcNow;

        await db.SaveChangesAsync(cancellationToken);

        return Results.Ok(new
        {
            ronde.Id,
            ronde.GameId,
            ronde.RondeNummer,
            ronde.Status,
            ronde.StartTijd
        });
    }
}