using System.Net;
using System.Net.Http.Json;
using backend.data;
using backend.model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests
{
    public sealed class TeamKeuzeIntegrationTest
    {
        [Fact]
        public async Task TeamKanKeuzeMakenTijdensActieveRonde()
        {
            using var factory = new TestApiFactory();
            using var client = factory.CreateClient();

            var userName = TestApiFactory.NewUserName();
            const string password = "T3st!Passw0rd-2026";

            await factory.CreateUserAsync("Team", userName, password);

            int gameId = 0;
            int keuzeId = 0;

            try
            {
                // Testspel, team, ronde en keuze aanmaken
                using (var scope = factory.Services.CreateScope())
                {
                    var db = scope.ServiceProvider
                        .GetRequiredService<gameflowDb>();

                    var game = new Serious_game
                    {
                        MaxAantalTeams = 4,
                        MaxTeamgrootte = 6
                    };

                    db.Games.Add(game);
                    await db.SaveChangesAsync();

                    gameId = game.Id;

                    var team = new Team
                    {
                        Teamnaam = "Testteam",
                        Groepscode = $"groep-{Guid.NewGuid():N}",
                        game = gameId
                    };

                    db.Teams.Add(team);

                    var ronde = new Ronde
                    {
                        GameId = gameId,
                        RondeNummer = 1,
                        Seizoen = "Zomer",
                        Tijdsduur = 30,
                        Status = "Actief",
                        StartTijd = DateTime.UtcNow
                    };

                    db.Rondes.Add(ronde);

                    var keuze = new Keuze
                    {
                        Naam = "Extra personeel",
                        Beschrijving = "Extra medewerkers aannemen",
                        Kosten = 500
                    };

                    db.Keuzes.Add(keuze);
                    await db.SaveChangesAsync();

                    keuzeId = keuze.Id;

                    // TeamMembership koppelen aan gebruiker
                    var userManager = scope.ServiceProvider
                        .GetRequiredService<
                            Microsoft.AspNetCore.Identity.UserManager<
                                Microsoft.AspNetCore.Identity.IdentityUser>>();

                    var user = await userManager.FindByNameAsync(userName);
                    Assert.NotNull(user);

                    db.TeamMemberships.Add(new backend.model.TeamMembership
                    {
                        TeamId = team.Id,
                        IdentityUserId = user.Id
                    });

                    await db.SaveChangesAsync();

                    // Inloggen
                    var loginResponse = await client.PostAsJsonAsync("/login", new
                    {
                        Gebruikersnaam = userName,
                        Wachtwoord = password
                    });

                    Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

                    // Keuze maken
                    var response = await client.PostAsJsonAsync(
                        "/teamkeuze/create",
                        new
                        {
                            RondeId = ronde.Id,
                            KeuzeId = keuze.Id
                        });

                    Assert.Equal(HttpStatusCode.Created, response.StatusCode);

                    // Controleren of de keuze opgeslagen is
                    var opgeslagenKeuze = await db.TeamKeuzes
                        .AsNoTracking()
                        .SingleAsync(tk =>
                            tk.TeamId == team.Id &&
                            tk.RondeId == ronde.Id &&
                            tk.KeuzeId == keuze.Id);

                    Assert.NotNull(opgeslagenKeuze);
                }
            }
            finally
            {
                await DeleteTestDataAsync(factory, gameId, keuzeId);
                await factory.DeleteUserByNameAsync(userName);
                // Testgegevens opruimen
                // Game, ronde, team, keuze en TeamKeuze moeten in de juiste FK-volgorde verwijderd worden.
            }
        }

        [Fact]
        public async Task TeamKanGeenKeuzeMakenTijdensAfgelopenRonde()
        {
            using var factory = new TestApiFactory();
            using var client = factory.CreateClient();
            
            var userName = TestApiFactory.NewUserName();
            const string password = "T3st!Passw0rd-2026";
            
            int gameId = 0;
            int keuzeId = 0;
            
            await factory.CreateUserAsync("Team", userName, password);
            
            try
            {
                using var scope = factory.Services.CreateScope();
                
                var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
                
                // Testspel aanmaken
                var game = new Serious_game
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                };
                
                db.Games.Add(game);
                await db.SaveChangesAsync();
                
                gameId = game.Id;
                
                // Team aanmaken
                var team = new Team
                {
                    Teamnaam = "Testteam",
                    Groepscode = $"groep-{Guid.NewGuid():N}",
                    game = gameId
                };
                
                db.Teams.Add(team);
                
                // Afgesloten ronde aanmaken
                var ronde = new Ronde
                {
                    GameId = gameId,
                    RondeNummer = 1,
                    Seizoen = "Zomer",
                    Tijdsduur = 30,
                    Status = "Afgesloten",
                    StartTijd = DateTime.UtcNow.AddMinutes(-30),
                    EindTijd = DateTime.UtcNow
                };
                
                db.Rondes.Add(ronde);
                
                // Geldige keuze aanmaken
                var keuze = new Keuze
                {
                    Naam = "Extra personeel",
                    Beschrijving = "Extra medewerkers aannemen",
                    Kosten = 500
                };
                
                db.Keuzes.Add(keuze);
                await db.SaveChangesAsync();
                
                keuzeId = keuze.Id;
                
                // Gebruiker aan team koppelen
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                
                var user = await userManager.FindByNameAsync(userName);
                Assert.NotNull(user);
                
                db.TeamMemberships.Add(new TeamMembership

                {
                    TeamId = team.Id,
                    IdentityUserId = user.Id
                });
                
                await db.SaveChangesAsync();
                
                // Inloggen
                var loginResponse = await client.PostAsJsonAsync("/login", new
                {
                    Gebruikersnaam = userName,
                    Wachtwoord = password
                });
                
                Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
                
                // Probeer keuze te maken tijdens afgesloten ronde
                var response = await client.PostAsJsonAsync("/teamkeuze/create", new
                {
                    RondeId = ronde.Id,
                    KeuzeId = keuze.Id
                });
                
                // Verwacht: keuze wordt geweigerd
                Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
                
                // Controleer dat niets is opgeslagen
                var aantalKeuzes = await db.TeamKeuzes
                .AsNoTracking()
                .CountAsync(tk =>
                tk.TeamId == team.Id &&
                tk.RondeId == ronde.Id);
                
                Assert.Equal(0, aantalKeuzes);
            }
            
            finally
        {
            await DeleteTestDataAsync(factory, gameId, keuzeId);
            await factory.DeleteUserByNameAsync(userName);
        }
    }
    [Fact] 
    public async Task OngeautoriseerdeGebruikerKanGeenKeuzeMaken()
        {
            using var factory = new TestApiFactory();
            using var client = factory.CreateClient();

            var response = await client.PostAsJsonAsync(
                "teamkeuze/create", 
                new
                {
                    RondeId = 1,
                    KeuzeId = 1
                });
            
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }

    [Fact] 
    public async Task AdminMagGeenTeamKeuzeMaken()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
            
        var gebruikersnaam = TestApiFactory.NewUserName();
        const string wachtwoord = "T3st!Passw0rd-2026";
            
        await factory.CreateUserAsync("Admin", gebruikersnaam, wachtwoord);
        try
        {
            // Inloggen als Admin
            var loginResponse = await client.PostAsJsonAsync(
                "/login",
                new
                {
                    Gebruikersnaam = gebruikersnaam,
                    Wachtwoord = wachtwoord
                });
                    
                Assert.Equal(
                    HttpStatusCode.OK,
                    loginResponse.StatusCode);
                
                // Proberen een teamkeuze te maken
                var response = await client.PostAsJsonAsync(
                    "/teamkeuze/create",
                    new
                    {
                        RondeId = 1,
                        KeuzeId = 1
                    });
                
                Assert.Equal(
                    HttpStatusCode.Forbidden,
                    response.StatusCode);
            }
        finally
        {
            await factory.DeleteUserByNameAsync(gebruikersnaam);
        }
    }

    [Fact]
    public async Task TeamMagGeenKeuzeMakenVoorAnderSpel()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        
        var gebruikersnaam = TestApiFactory.NewUserName();
        const string wachtwoord = "T3st!Passw0rd-2026";
        
        int gameId1 = 0;
        int gameId2 = 0;
        int keuzeId = 0;
        
        await factory.CreateUserAsync("Team", gebruikersnaam, wachtwoord);
        
        try
        {
            int teamId;
            int rondeId;
            
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                .GetRequiredService<gameflowDb>();
                
                // Maak twee verschillende spellen aan
                var game1 = new Serious_game
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                };
                
                var game2 = new Serious_game
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                };

                db.Games.AddRange(game1, game2);
                await db.SaveChangesAsync();

                gameId1 = game1.Id;
                gameId2 = game2.Id;

                // Team hoort bij Game 1
                var team = new Team
                {
                    Teamnaam = "Testteam",
                    Groepscode = $"groep-{Guid.NewGuid():N}",
                    game = gameId1
                };

                db.Teams.Add(team);

                // Actieve ronde hoort bij Game 2
                var ronde = new Ronde
                {
                    GameId = gameId2,
                    RondeNummer = 1,
                    Seizoen = "Zomer",
                    Tijdsduur = 30,
                    Status = "Actief",
                    StartTijd = DateTime.UtcNow
                };

                db.Rondes.Add(ronde);

                var keuze = new Keuze
                {
                    Naam = "Extra personeel",
                    Beschrijving = "Extra medewerkers aannemen",
                    Kosten = 500
                };

                db.Keuzes.Add(keuze);
                await db.SaveChangesAsync();

                teamId = team.Id;
                rondeId = ronde.Id;
                keuzeId = keuze.Id;

                // Gebruiker koppelen aan Team 1
                var userManager = scope.ServiceProvider
                    .GetRequiredService<UserManager<IdentityUser>>();

                var user = await userManager.FindByNameAsync(gebruikersnaam);
                Assert.NotNull(user);

                db.TeamMemberships.Add(new TeamMembership
                {
                    TeamId = teamId,
                    IdentityUserId = user.Id
                });

                await db.SaveChangesAsync();
            }

            // Inloggen als Team-gebruiker
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = gebruikersnaam,
                Wachtwoord = wachtwoord
            });

            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            // Probeer een keuze te maken in Game 2
            var response = await client.PostAsJsonAsync(
                "/teamkeuze/create",
                new
                {
                    RondeId = rondeId,
                    KeuzeId = keuzeId
                });

            // De gebruiker hoort bij Game 1, niet Game 2
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

            // Controleer dat geen keuze is opgeslagen
            using var controleScope = factory.Services.CreateScope();

            var controleDb = controleScope.ServiceProvider
                .GetRequiredService<gameflowDb>();

            var aantalKeuzes = await controleDb.TeamKeuzes
                .AsNoTracking()
                .CountAsync(tk =>
                    tk.TeamId == teamId &&
                    tk.RondeId == rondeId);

            Assert.Equal(0, aantalKeuzes);
        }
        finally
        {
            // Eerst gegevens van Game 1 opruimen
            await DeleteTestDataAsync(factory, gameId1, 0);

            // Daarna gegevens van Game 2 en de keuze opruimen
            await DeleteTestDataAsync(factory, gameId2, keuzeId);

            await factory.DeleteUserByNameAsync(gebruikersnaam);
        }
    }

    [Fact]
    public async Task TeamMagMeerdereKeuzesMakenTijdensDezelfdeRonde()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        
        var gebruikersnaam = TestApiFactory.NewUserName();
        const string wachtwoord = "T3st!Passw0rd-2026";
        
        int gameId = 0;
        int keuzeId1 = 0;
        int keuzeId2 = 0;
        
        await factory.CreateUserAsync("Team", gebruikersnaam, wachtwoord);
        
        try
        {
            int teamId;
            int rondeId;
            
            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider
                .GetRequiredService<gameflowDb>();
                
                // Testspel aanmaken
                var game = new Serious_game
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                };
                
                db.Games.Add(game);
                await db.SaveChangesAsync();
    
                gameId = game.Id;
                
                // Team aanmaken
                var team = new Team
                {
                    Teamnaam = "Testteam",
                    Groepscode = $"groep-{Guid.NewGuid():N}",
                    game = gameId
                };
                
                db.Teams.Add(team);
                
                // Actieve ronde aanmaken
                var ronde = new Ronde
                {
                    GameId = gameId,
                    RondeNummer = 1,
                    Seizoen = "Zomer",
                    Tijdsduur = 30,
                    Status = "Actief",
                    StartTijd = DateTime.UtcNow
                };
                
                db.Rondes.Add(ronde);
                
                // Twee verschillende keuzes aanmaken
                var keuze1 = new Keuze
                {
                    Naam = "Extra personeel",
                    Beschrijving = "Extra medewerkers aannemen",
                    Kosten = 500
                };
                
                var keuze2 = new Keuze
                {
                    Naam = "Duurzame producten",
                    Beschrijving = "Duurzamere producten inkopen",
                    Kosten = 300
                };
                
                db.Keuzes.AddRange(keuze1, keuze2);
                await db.SaveChangesAsync();
                
                teamId = team.Id;
                rondeId = ronde.Id;
                keuzeId1 = keuze1.Id;
                keuzeId2 = keuze2.Id;
                
                // Gebruiker koppelen aan het team
                var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();
                
                var user = await userManager.FindByNameAsync(gebruikersnaam);
                Assert.NotNull(user);
                
                db.TeamMemberships.Add(new TeamMembership
                {
                    TeamId = teamId,
                    IdentityUserId = user.Id
                });
                
                await db.SaveChangesAsync();
            }
            
            // Inloggen
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = gebruikersnaam,
                Wachtwoord = wachtwoord
            });
            
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
            
            // Eerste keuze maken
            var eersteResponse = await client.PostAsJsonAsync(
                "/teamkeuze/create",
                new
                {
                    RondeId = rondeId,
                    KeuzeId = keuzeId1
                });
                
                Assert.Equal(HttpStatusCode.Created, eersteResponse.StatusCode);
                
                // Tweede keuze maken tijdens dezelfde ronde
                var tweedeResponse = await client.PostAsJsonAsync(
                    "/teamkeuze/create",
                    new
                    {
                        RondeId = rondeId,
                        KeuzeId = keuzeId2
                    });
                    
                    Assert.Equal(HttpStatusCode.Created, tweedeResponse.StatusCode);
                    // Controleer beide opgeslagen keuzes
                    using var controleScope = factory.Services.CreateScope();
                    
                    var controleDb = controleScope.ServiceProvider.GetRequiredService<gameflowDb>();
                    
                    var gemaakteKeuzes = await controleDb.TeamKeuzes
                    .AsNoTracking()
                    .Where(tk =>
                    tk.TeamId == teamId &&
                    tk.RondeId == rondeId)
                    .ToListAsync();
                    
                    Assert.Equal(2, gemaakteKeuzes.Count);
                    
                    Assert.Contains(gemaakteKeuzes,
                    tk => tk.KeuzeId == keuzeId1);
                    
                    Assert.Contains(gemaakteKeuzes,
                    tk => tk.KeuzeId == keuzeId2);
            }
            finally
            {
                // Eerst de gemaakte keuzes en het spel opruimen
                await DeleteTestDataAsync(factory, gameId, keuzeId1);
                
                // Tweede testkeuze apart verwijderen
                if (keuzeId2 != 0)
                {
                    using var scope = factory.Services.CreateScope();
                    
                    var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
                    var keuze2 = await db.Keuzes.FindAsync(keuzeId2);
                    
                    if (keuze2 is not null)
                    {
                        db.Keuzes.Remove(keuze2);
                        await db.SaveChangesAsync();
                    }
                }
            await factory.DeleteUserByNameAsync(gebruikersnaam);
        }
    }

        private static async Task DeleteTestDataAsync(TestApiFactory factory, int gameId, int keuzeId)
        {
            if (gameId == 0)
            return;
        
            using var scope = factory.Services.CreateScope();
        
            var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
        
            var teamIds = await db.Teams
            .Where(t => t.game == gameId)
            .Select(t => t.Id)
            .ToListAsync();
        
            var rondeIds = await db.Rondes
            .Where(r => r.GameId == gameId)
            .Select(r => r.Id)
            .ToListAsync();
        
            // Verwijder eerst gemaakte keuzes
            var teamKeuzes = await db.TeamKeuzes
            .Where(tk => teamIds.Contains(tk.TeamId))
            .ToListAsync();
        
            db.TeamKeuzes.RemoveRange(teamKeuzes);
        
            // Verwijder memberships
            var memberships = await db.TeamMemberships
            .Where(m => teamIds.Contains(m.TeamId))
            .ToListAsync();
        
            db.TeamMemberships.RemoveRange(memberships);
        
            // Verwijder rondes
            var rondes = await db.Rondes
            .Where(r => rondeIds.Contains(r.Id))
            .ToListAsync();
        
            db.Rondes.RemoveRange(rondes);
        
            // Verwijder teams
            var teams = await db.Teams
            .Where(t => t.game == gameId)
            .ToListAsync();
        
            db.Teams.RemoveRange(teams);
        
            // Verwijder spel
            var game = await db.Games.FindAsync(gameId);
        
            if (game is not null)
            db.Games.Remove(game);

            // Verwijder de aangemaakte testkeuze
            if (keuzeId != 0)
            {
                var keuze = await db.Keuzes.FindAsync(keuzeId);

                if (keuze is not null)
                {
                    db.Keuzes.Remove(keuze);
                }
            }

            await db.SaveChangesAsync();
        }
    }
}