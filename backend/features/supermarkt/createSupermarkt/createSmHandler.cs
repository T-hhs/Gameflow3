using Microsoft.EntityFrameworkCore;
using backend.data;

public static class CreateSmHandler
{
    public static async Task<IResult> CreateSmHandle(
        CreateSmRequest request, gameflowDb db, CancellationToken cancellationToken)
    {
        var supermarkt = new Supermarkt { Naam = request.Naam};

        var team = await db.Teams
            .FirstOrDefaultAsync(team => team.Id == request.team, cancellationToken);

        if (team is null)
        {
            return TypedResults.BadRequest("No such team found");
        }

        var scenario = request.scenario;

        db.Kpis.Add(new KPI {
            Naam = "Geld", 
            Beschrijving = "Het beschikbare aantal geld voor jouw supermarkt.",
            Waarde = scenario.geld,
            Supermarkt = supermarkt.Id
        });

        db.Kpis.Add(new KPI {
            Naam = "Klanttevredenheid", 
            Beschrijving = "Hoe tevreden klanten zijn met jouw supermarkt.",
            Waarde = scenario.klanttevredenheid,
            Supermarkt = supermarkt.Id
        });

        db.Kpis.Add(new KPI {
            Naam = "Oppervlakte", 
            Beschrijving = "De oppervlakte van het winkelgebied binnen jouw supermarkt.",
            Waarde = scenario.oppervlakte,
            Supermarkt = supermarkt.Id
        });
        
        db.Supermarkt.Add(supermarkt);
        await db.SaveChangesAsync(cancellationToken);

        var response = new CreateSmResponse(supermarkt.Id, supermarkt.Naam);
        
        return TypedResults.CreatedAtRoute(
            response,
            routeName: "GetSupermarkt",
            routeValues: new { id = supermarkt.Id });
    }
}
