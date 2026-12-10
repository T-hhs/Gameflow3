using System.Net;
using System.Net.Http.Json;
using backend.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests;

public sealed class GameTeamLimitsTest
{
    [Fact]
    public async Task SpelleiderCanCreateGameAndReadItsLimits()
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

            var createResponse = await client.PostAsJsonAsync("/game/create", new
            {
                MaxAantalTeams = 4,
                MaxTeamgrootte = 6
            });

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
            var createdGame =
                await createResponse.Content.ReadFromJsonAsync<GameResponse>();
            Assert.NotNull(createdGame);
            gameId = createdGame.Id;
            Assert.Equal(4, createdGame.MaxAantalTeams);
            Assert.Equal(6, createdGame.MaxTeamgrootte);

            var getResponse = await client.GetAsync($"/game/get/{createdGame.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
            var storedGame =
                await getResponse.Content.ReadFromJsonAsync<GameResponse>();

            Assert.Equal(createdGame, storedGame);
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
    public async Task TeamAccountCannotCreateGames()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        await factory.CreateUserAsync("Team", userName, password);

        try
        {
            await LoginAsync(client, userName, password);

            var response = await client.PostAsJsonAsync("/game/create", new
            {
                MaxAantalTeams = 4,
                MaxTeamgrootte = 6
            });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task GameRejectsInvalidLimits()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        await factory.CreateUserAsync("Spelleider", userName, password);

        try
        {
            await LoginAsync(client, userName, password);

            var invalidTeamCount = await client.PostAsJsonAsync("/game/create", new
            {
                MaxAantalTeams = 0,
                MaxTeamgrootte = 6
            });

            Assert.Equal(HttpStatusCode.BadRequest, invalidTeamCount.StatusCode);

            var invalidTeamSize = await client.PostAsJsonAsync("/game/create", new
            {
                MaxAantalTeams = 4,
                MaxTeamgrootte = 1
            });

            Assert.Equal(HttpStatusCode.BadRequest, invalidTeamSize.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task GameRejectsTeamsBeyondConfiguredMaximum()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        await factory.CreateUserAsync("Spelleider", userName, password);
        int gameId = 0;

        try
        {
            await LoginAsync(client, userName, password);
            var gameResponse = await client.PostAsJsonAsync("/game/create", new
            {
                MaxAantalTeams = 1,
                MaxTeamgrootte = 3
            });
            Assert.Equal(HttpStatusCode.Created, gameResponse.StatusCode);
            var game = await gameResponse.Content.ReadFromJsonAsync<GameResponse>();
            Assert.NotNull(game);
            gameId = game.Id;

            var firstTeam = await CreateTeamAsync(client, gameId, "Team 1", "groep-1");
            Assert.Equal(HttpStatusCode.Created, firstTeam.StatusCode);

            var secondTeam = await CreateTeamAsync(client, gameId, "Team 2", "groep-2");
            Assert.Equal(HttpStatusCode.Conflict, secondTeam.StatusCode);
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
    public async Task TeamCannotExceedConfiguredSize()
    {
        using var factory = new TestApiFactory();
        using var spelleiderClient = factory.CreateClient();
        using var firstTeamClient = factory.CreateClient();
        using var secondTeamClient = factory.CreateClient();
        using var thirdTeamClient = factory.CreateClient();
        var spelleiderName = TestApiFactory.NewUserName();
        var firstMemberName = TestApiFactory.NewUserName();
        var secondMemberName = TestApiFactory.NewUserName();
        var thirdMemberName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        int gameId = 0;
        int teamId = 0;

        await factory.CreateUserAsync("Spelleider", spelleiderName, password);
        await factory.CreateUserAsync("Team", firstMemberName, password);
        await factory.CreateUserAsync("Team", secondMemberName, password);
        await factory.CreateUserAsync("Team", thirdMemberName, password);

        try
        {
            await LoginAsync(spelleiderClient, spelleiderName, password);
            var gameResponse = await spelleiderClient.PostAsJsonAsync(
                "/game/create",
                new { MaxAantalTeams = 2, MaxTeamgrootte = 2 });
            Assert.Equal(HttpStatusCode.Created, gameResponse.StatusCode);
            var game = await gameResponse.Content.ReadFromJsonAsync<GameResponse>();
            Assert.NotNull(game);
            gameId = game.Id;

            var createTeamResponse = await CreateTeamAsync(
                spelleiderClient,
                gameId,
                "Vol team",
                "vol-team");
            Assert.True(
                createTeamResponse.StatusCode == HttpStatusCode.Created,
                await createTeamResponse.Content.ReadAsStringAsync());
            var team = await createTeamResponse.Content
                .ReadFromJsonAsync<CreateTeamResponse>();
            Assert.NotNull(team);
            teamId = team.Id;

            await LoginAsync(firstTeamClient, firstMemberName, password);
            var firstJoin = await JoinTeamAsync(firstTeamClient, team);
            Assert.Equal(HttpStatusCode.OK, firstJoin.StatusCode);

            await LoginAsync(secondTeamClient, secondMemberName, password);
            var secondJoin = await JoinTeamAsync(secondTeamClient, team);
            Assert.Equal(HttpStatusCode.OK, secondJoin.StatusCode);

            await LoginAsync(thirdTeamClient, thirdMemberName, password);
            var thirdJoin = await JoinTeamAsync(thirdTeamClient, team);
            Assert.Equal(HttpStatusCode.Conflict, thirdJoin.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(spelleiderName);
            await factory.DeleteUserByNameAsync(firstMemberName);
            await factory.DeleteUserByNameAsync(secondMemberName);
            await factory.DeleteUserByNameAsync(thirdMemberName);
            if (gameId != 0)
            {
                await DeleteGameAsync(factory, gameId);
            }
        }
    }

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

    private static Task<HttpResponseMessage> CreateTeamAsync(
        HttpClient client,
        int gameId,
        string teamName,
        string groupCode)
    {
        return client.PostAsJsonAsync("/team/create", new
        {
            Teamnaam = teamName,
            Groepscode = groupCode,
            game = gameId
        });
    }

    private static Task<HttpResponseMessage> JoinTeamAsync(
        HttpClient client,
        CreateTeamResponse team)
    {
        return client.PostAsJsonAsync("/team/login", new
        {
            Teamnaam = team.Teamnaam,
            Groepscode = team.Groepscode
        });
    }

    private static async Task DeleteGameAsync(
        TestApiFactory factory,
        int gameId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
        var teams = await db.Teams.Where(team => team.game == gameId).ToListAsync();
        db.Teams.RemoveRange(teams);

        var game = await db.Games.FindAsync(gameId);
        if (game is not null)
        {
            db.Games.Remove(game);
        }

        await db.SaveChangesAsync();
    }
}
