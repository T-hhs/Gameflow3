using System.Net;
using System.Net.Http.Json;
using backend.data;
using backend.model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests;

public sealed class TeamKeuzeIntegrationTest
{
    private const string Wachtwoord = "T3st!Passw0rd-2026";

    [Fact]
    public async Task TeamKanKeuzeMakenTijdensActieveRonde()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var gebruiker = TestApiFactory.NewUserName();
        await factory.CreateUserAsync("Team", gebruiker, Wachtwoord);

        var data = new TestData();

        try
        {
            data = await MaakTestgegevensAsync(factory, gebruiker);
            await LoginAsync(client, gebruiker);

            var response = await MaakKeuzeAsync(
                client, data.RondeId, data.KeuzeIds[0]);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();

            var opgeslagen = await db.TeamKeuzes.AsNoTracking()
                .SingleAsync(tk =>
                    tk.TeamId == data.TeamId &&
                    tk.RondeId == data.RondeId &&
                    tk.KeuzeId == data.KeuzeIds[0]);

            Assert.NotNull(opgeslagen);
        }
        finally
        {
            await RuimOpAsync(factory, data, gebruiker);
        }
    }

    [Fact]
    public async Task TeamKanGeenKeuzeMakenTijdensAfgelopenRonde()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var gebruiker = TestApiFactory.NewUserName();
        await factory.CreateUserAsync("Team", gebruiker, Wachtwoord);

        var data = new TestData();

        try
        {
            data = await MaakTestgegevensAsync(
                factory, gebruiker, status: "Afgesloten");

            await LoginAsync(client, gebruiker);

            var response = await MaakKeuzeAsync(
                client, data.RondeId, data.KeuzeIds[0]);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(0, await TelTeamKeuzesAsync(factory, data));
        }
        finally
        {
            await RuimOpAsync(factory, data, gebruiker);
        }
    }

    [Fact]
    public async Task OngeautoriseerdeGebruikerKanGeenKeuzeMaken()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var response = await MaakKeuzeAsync(client, 1, 1);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AdminMagGeenTeamKeuzeMaken()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var gebruiker = TestApiFactory.NewUserName();
        await factory.CreateUserAsync("Admin", gebruiker, Wachtwoord);

        try
        {
            await LoginAsync(client, gebruiker);

            var response = await MaakKeuzeAsync(client, 1, 1);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(gebruiker);
        }
    }

    [Fact]
    public async Task TeamMagGeenKeuzeMakenVoorAnderSpel()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var gebruiker = TestApiFactory.NewUserName();
        await factory.CreateUserAsync("Team", gebruiker, Wachtwoord);

        var data = new TestData();

        try
        {
            data = await MaakTestgegevensAsync(
                factory, gebruiker, anderSpel: true);

            await LoginAsync(client, gebruiker);

            var response = await MaakKeuzeAsync(
                client, data.RondeId, data.KeuzeIds[0]);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal(0, await TelTeamKeuzesAsync(factory, data));
        }
        finally
        {
            await RuimOpAsync(factory, data, gebruiker);
        }
    }

    [Fact]
    public async Task TeamMagMeerdereKeuzesMakenTijdensDezelfdeRonde()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var gebruiker = TestApiFactory.NewUserName();
        await factory.CreateUserAsync("Team", gebruiker, Wachtwoord);

        var data = new TestData();

        try
        {
            data = await MaakTestgegevensAsync(
                factory, gebruiker, aantalKeuzes: 2);

            await LoginAsync(client, gebruiker);

            foreach (var keuzeId in data.KeuzeIds)
            {
                var response = await MaakKeuzeAsync(
                    client, data.RondeId, keuzeId);

                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            }

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();

            var gemaakteKeuzes = await db.TeamKeuzes.AsNoTracking()
                .Where(tk =>
                    tk.TeamId == data.TeamId &&
                    tk.RondeId == data.RondeId)
                .ToListAsync();

            Assert.Equal(2, gemaakteKeuzes.Count);

            foreach (var keuzeId in data.KeuzeIds)
            {
                Assert.Contains(
                    gemaakteKeuzes,
                    tk => tk.KeuzeId == keuzeId);
            }
        }
        finally
        {
            await RuimOpAsync(factory, data, gebruiker);
        }
    }

    // HELPERMETHODES

    private static async Task LoginAsync(
        HttpClient client,
        string gebruiker)
    {
        var response = await client.PostAsJsonAsync("/login", new
        {
            Gebruikersnaam = gebruiker,
            Wachtwoord
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static Task<HttpResponseMessage> MaakKeuzeAsync(
        HttpClient client,
        int rondeId,
        int keuzeId)
    {
        return client.PostAsJsonAsync("/teamkeuze/create", new
        {
            RondeId = rondeId,
            KeuzeId = keuzeId
        });
    }

    private static async Task<TestData> MaakTestgegevensAsync(
        TestApiFactory factory,
        string gebruiker,
        string status = "Actief",
        bool anderSpel = false,
        int aantalKeuzes = 1)
    {
        var data = new TestData();

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();

        try
        {
            var game = new Serious_game
            {
                MaxAantalTeams = 4,
                MaxTeamgrootte = 6
            };

            db.Games.Add(game);
            await db.SaveChangesAsync();

            data.GameIds.Add(game.Id);

            var rondeGameId = game.Id;

            if (anderSpel)
            {
                var tweedeGame = new Serious_game
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                };

                db.Games.Add(tweedeGame);
                await db.SaveChangesAsync();

                data.GameIds.Add(tweedeGame.Id);
                rondeGameId = tweedeGame.Id;
            }

            var team = new Team
            {
                Teamnaam = "Testteam",
                Groepscode = $"groep-{Guid.NewGuid():N}",
                game = game.Id
            };

            var ronde = new Ronde
            {
                GameId = rondeGameId,
                RondeNummer = 1,
                Seizoen = "Zomer",
                Tijdsduur = 30,
                Status = status,
                StartTijd = DateTime.UtcNow.AddMinutes(-30),
                EindTijd = status == "Afgesloten"
                    ? DateTime.UtcNow
                    : null
            };

            db.Teams.Add(team);
            db.Rondes.Add(ronde);

            for (int i = 0; i < aantalKeuzes; i++)
            {
                var keuze = new Keuze
                {
                    Naam = $"Testkeuze {i + 1}",
                    Beschrijving = $"Beschrijving {i + 1}",
                    Kosten = 500
                };

                db.Keuzes.Add(keuze);
            }

            await db.SaveChangesAsync();

            data.TeamId = team.Id;
            data.RondeId = ronde.Id;

            data.KeuzeIds.AddRange(
                db.ChangeTracker.Entries<Keuze>()
                    .Where(e => e.Entity.Id > 0 &&
                                e.Entity.Naam.StartsWith("Testkeuze "))
                    .Select(e => e.Entity.Id));

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            var user = await userManager.FindByNameAsync(gebruiker);
            Assert.NotNull(user);

            db.TeamMemberships.Add(new TeamMembership
            {
                TeamId = team.Id,
                IdentityUserId = user.Id
            });

            await db.SaveChangesAsync();

            return data;
        }
        catch
        {
            await RuimTestgegevensOpAsync(factory, data);
            throw;
        }
    }

    private static async Task<int> TelTeamKeuzesAsync(
        TestApiFactory factory,
        TestData data)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();

        return await db.TeamKeuzes.AsNoTracking()
            .CountAsync(tk =>
                tk.TeamId == data.TeamId &&
                tk.RondeId == data.RondeId);
    }

    private static async Task RuimOpAsync(
        TestApiFactory factory,
        TestData data,
        string gebruiker)
    {
        try
        {
            await RuimTestgegevensOpAsync(factory, data);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(gebruiker);
        }
    }

    private static async Task RuimTestgegevensOpAsync(
        TestApiFactory factory,
        TestData data)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();

        if (data.TeamId != 0)
        {
            db.TeamKeuzes.RemoveRange(
                await db.TeamKeuzes
                    .Where(tk => tk.TeamId == data.TeamId)
                    .ToListAsync());

            db.TeamMemberships.RemoveRange(
                await db.TeamMemberships
                    .Where(m => m.TeamId == data.TeamId)
                    .ToListAsync());
        }

        if (data.RondeId != 0)
        {
            var ronde = await db.Rondes.FindAsync(data.RondeId);
            if (ronde is not null)
                db.Rondes.Remove(ronde);
        }

        if (data.TeamId != 0)
        {
            var team = await db.Teams.FindAsync(data.TeamId);
            if (team is not null)
                db.Teams.Remove(team);
        }

        foreach (var keuzeId in data.KeuzeIds)
        {
            var keuze = await db.Keuzes.FindAsync(keuzeId);
            if (keuze is not null)
                db.Keuzes.Remove(keuze);
        }

        foreach (var gameId in data.GameIds)
        {
            var game = await db.Games.FindAsync(gameId);
            if (game is not null)
                db.Games.Remove(game);
        }

        await db.SaveChangesAsync();
    }

    private sealed class TestData
    {
        public List<int> GameIds { get; } = new();
        public List<int> KeuzeIds { get; } = new();

        public int TeamId { get; set; }
        public int RondeId { get; set; }
    }
}