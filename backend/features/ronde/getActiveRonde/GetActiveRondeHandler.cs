using backend.data;
using Microsoft.EntityFrameworkCore;

namespace backend.features.ronde.getActiveRonde;

public static class GetActiveRondeHandler
{
    public static async Task<IResult> Handle(
        int gameId,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        //Zoek de actieve ronde van het spel
        var ronde = await db.Rondes
        .AsNoTracking()
        .FirstOrDefaultAsync(
            r => r.GameId == gameId && 
                 r.Status == "Actief",
            cancellationToken);
        
        //Controleer of de ronde bestaat
        if (ronde is null)
        {
            return Results.NotFound("Er is geen actieve ronde voor dit spel.");
        }

        return Results.Ok(new
        {
            ronde.Id,
            ronde.GameId,
            ronde.RondeNummer,
            ronde.Seizoen,
            ronde.Tijdsduur,
            ronde.Status,
            ronde.StartTijd,
            ronde.EindTijd
        });
    }
}