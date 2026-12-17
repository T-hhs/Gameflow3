using Microsoft.EntityFrameworkCore;
using backend.data;

public static class SmStartscenario
{
    public static async void SmStartscenarioHandle(
        StartScenario scenario, Supermarkt supermarkt, gameflowDb db, CancellationToken cancellationToken
    )
    {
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

        await db.SaveChangesAsync(cancellationToken);
    }
}