using System.Net;
using System.Net.Http.Json;
using backend.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests;

public sealed class RondeIntegrationTest
{
    [Fact]
    public async Task SpelleiderCanCreateStartAndEndRonde()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";

        int gameId = 0;

        await factory.CreateUserAsync(
            "Spelleider", userName, password);

        try
        {
            // Inloggen als Spelleider
            var loginResponse = await client.PostAsJsonAsync(
                "/login",
                new
                {
                    Gebruikersnaam = userName,
                    Wachtwoord = password
                });

            Assert.Equal(
                HttpStatusCode.OK,
                loginResponse.StatusCode);

            // Spel aanmaken
            var gameResponse = await client.PostAsJsonAsync(
                "/game/create",
                new
                {
                    MaxAantalTeams = 4,
                    MaxTeamgrootte = 6
                });

            Assert.Equal(
                HttpStatusCode.Created,
                gameResponse.StatusCode);

            var game = await gameResponse.Content
                .ReadFromJsonAsync<GameResponse>();

            Assert.NotNull(game);
            gameId = game.Id;

            // Ronde aanmaken
            var createResponse = await client.PostAsJsonAsync(
                "/ronde/create",
                new
                {
                    GameId = gameId,
                    RondeNummer = 1,
                    Seizoen = "Zomer",
                    Tijdsduur = 30
                });

            Assert.Equal(
                HttpStatusCode.Created,
                createResponse.StatusCode);

            var ronde = await createResponse.Content
                .ReadFromJsonAsync<RondeResponse>();

            Assert.NotNull(ronde);
            Assert.Equal("Gepland", ronde.Status);

            // Ronde starten
            var startResponse = await client.PostAsync(
                $"/ronde/{ronde.Id}/start", null);

            Assert.Equal(
                HttpStatusCode.OK,
                startResponse.StatusCode);

            // Ronde afsluiten
            var endResponse = await client.PostAsync(
                $"/ronde/{ronde.Id}/end", null);

            Assert.Equal(
                HttpStatusCode.OK,
                endResponse.StatusCode);

            // Database controleren
            using var scope = factory.Services.CreateScope();

            var db = scope.ServiceProvider
                .GetRequiredService<gameflowDb>();

            var storedRonde = await db.Rondes
                .AsNoTracking()
                .SingleAsync(r => r.Id == ronde.Id);

            Assert.Equal("Afgesloten", storedRonde.Status);
            Assert.NotNull(storedRonde.StartTijd);
            Assert.NotNull(storedRonde.EindTijd);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);

            if (gameId != 0)
            {
                await DeleteGameAsync(factory, gameId);
            }
        }
    }

    [Fact]
    public async Task GetActiveRondeReturnsCorrectStatusDuringLifecycle()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        
        int gameId = 0;
        
        await factory.CreateUserAsync("Spelleider", userName, password);
        
        try
        {
            await LoginAsync(client, userName, password);

            gameId = await CreateGameAsync(client);

            var ronde = await CreateRondeAsync(client, gameId);
            
            // Test 1: nog geen actieve ronde
            var beforeStart = await client.GetAsync($"/ronde/game/{gameId}/active");
            
            Assert.Equal(HttpStatusCode.NotFound, beforeStart.StatusCode);
            
            // Ronde starten
            var startResponse = await client.PostAsync($"/ronde/{ronde.Id}/start", null);
            
            Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);
            
            // Test 2: actieve ronde ophalen
            var activeResponse = await client.GetAsync($"/ronde/game/{gameId}/active");
            
            Assert.Equal(HttpStatusCode.OK, activeResponse.StatusCode);
            
            var activeRonde = await activeResponse.Content.ReadFromJsonAsync<RondeResponse>();
            
            Assert.NotNull(activeRonde);
            Assert.Equal(ronde.Id, activeRonde.Id);
            Assert.Equal("Actief", activeRonde.Status);
            
            // Ronde afsluiten
            var endResponse = await client.PostAsync($"/ronde/{ronde.Id}/end", null);
            
            Assert.Equal(HttpStatusCode.OK, endResponse.StatusCode);
            
            // Test 3: geen actieve ronde meer
            var afterEnd = await client.GetAsync($"/ronde/game/{gameId}/active");
            
            Assert.Equal(HttpStatusCode.NotFound, afterEnd.StatusCode);
        }
        
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
            
            if (gameId != 0)
            {
                await DeleteGameAsync(factory, gameId);
            }
        }
    }

    //Helper methodes
    private static async Task LoginAsync(
        HttpClient client,
        string userName,
        string password)

        {
            var response = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = password
            });
            
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    
    private static async Task<int> CreateGameAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/game/create", new
        {
            MaxAantalTeams = 4,
            MaxTeamGrootte = 6
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var game = await response.Content.ReadFromJsonAsync<GameResponse>();

        Assert.NotNull(game);

        return game.Id;
    }

    private static async Task<RondeResponse> CreateRondeAsync(HttpClient client, int gameId)
    {
        var response = await client.PostAsJsonAsync("/ronde/create", new
        {
            GameId = gameId,
            RondeNummer = 1,
            Seizoen = "Zomer",
            Tijdsduur = 30
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var ronde = await response.Content.ReadFromJsonAsync<RondeResponse>();

        Assert.NotNull(ronde);

        return ronde;
    }

    private static async Task DeleteGameAsync(
        TestApiFactory factory,
        int gameId)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<gameflowDb>();

        var game = await db.Games.FindAsync(gameId);

        if (game is not null)
        {
            db.Games.Remove(game);
            await db.SaveChangesAsync();
        }
    }
}