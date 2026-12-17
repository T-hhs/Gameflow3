using backend.data;
using Microsoft.EntityFrameworkCore;

namespace backend.features.ronde.endRonde;

public static class EndRondeHandler
{
    public static async Task<IResult> Handle(
        int id,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        //Zoek de ronde in de database
        var ronde = await db.Rondes
        .FirstOrDefaultAsync(
            r => r.Id == id,
            cancellationToken);
        
        //Controleer of de ronde bestaat
        if (ronde is null)
        {
            return Results.NotFound("Ronde bestaat niet.");
        }

        //Alleen een actieve ronde mag worden afgesloten
        if (ronde.Status != "Actief")
        {
            return Results.Conflict("Alleen een actieve ronde kan worden afgesloten.");
        }

        //Sluit de ronde
        ronde.Status = "Afgesloten";
        ronde.EindTijd = DateTime.UtcNow;

        //Sla de wijzingingen op
        await db.SaveChangesAsync(cancellationToken);

        return Results.Ok(new
        {
            ronde.Id,
            ronde.GameId,
            ronde.RondeNummer,
            ronde.Status,
            ronde.StartTijd,
            ronde.EindTijd
        });
    }
}