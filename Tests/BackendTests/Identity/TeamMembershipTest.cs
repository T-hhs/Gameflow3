using System.Net;
using System.Net.Http.Json;
using backend.data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests;

public sealed class TeamMembershipTest
{
    [Fact]
    public async Task TeamEndpointRequiresAuthentication()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var team = await CreateTeamAsync(factory);

        try
        {
            var response = await JoinTeamAsync(client, team);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

            var currentTeamResponse = await client.GetAsync("/team/me");
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                currentTeamResponse.StatusCode);
        }
        finally
        {
            await DeleteTeamAsync(factory, team.Id);
        }
    }

    [Fact]
    public async Task NonTeamAccountCannotJoinTeam()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        var team = await CreateTeamAsync(factory);
        await factory.CreateUserAsync("Admin", userName, password);

        try
        {
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var joinResponse = await JoinTeamAsync(client, team);

            Assert.Equal(HttpStatusCode.Forbidden, joinResponse.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
            await DeleteTeamAsync(factory, team.Id);
        }
    }

    [Fact]
    public async Task TeamUserCanJoinSameTeamAgainButCannotJoinAnotherTeam()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        var team = await CreateTeamAsync(factory, "Team 1", "groep-1");
        var otherTeam = await CreateTeamAsync(factory, "Team 2", "groep-2");

        await factory.CreateUserAsync("Team", userName, password);

        try
        {
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var firstJoinResponse = await JoinTeamAsync(client, team);
            Assert.Equal(HttpStatusCode.OK, firstJoinResponse.StatusCode);

            var repeatedJoinResponse = await JoinTeamAsync(client, team);
            Assert.Equal(HttpStatusCode.OK, repeatedJoinResponse.StatusCode);

            var otherTeamResponse = await JoinTeamAsync(client, otherTeam);
            Assert.Equal(HttpStatusCode.Conflict, otherTeamResponse.StatusCode);

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();
            var user = await userManager.FindByNameAsync(userName);
            Assert.NotNull(user);

            var memberships = await db.TeamMemberships
                .Where(membership => membership.IdentityUserId == user.Id)
                .ToListAsync();

            var membership = Assert.Single(memberships);
            Assert.Equal(team.Id, membership.TeamId);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
            await DeleteTeamAsync(factory, team.Id);
            await DeleteTeamAsync(factory, otherTeam.Id);
        }
    }

    [Fact]
    public async Task TeamUserCanRetrieveTheirLinkedTeam()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";
        var team = await CreateTeamAsync(factory, "Team 1", "groep-1");

        await factory.CreateUserAsync("Team", userName, password);

        try
        {
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var unlinkedResponse = await client.GetAsync("/team/me");
            Assert.Equal(HttpStatusCode.NotFound, unlinkedResponse.StatusCode);

            var joinResponse = await JoinTeamAsync(client, team);
            Assert.Equal(HttpStatusCode.OK, joinResponse.StatusCode);

            var response = await client.GetAsync("/team/me");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var linkedTeam = await response.Content.ReadFromJsonAsync<GetMyTeamResponse>();
            Assert.NotNull(linkedTeam);
            Assert.Equal(team.Teamnaam, linkedTeam.Teamnaam);
            Assert.Equal(team.game, linkedTeam.Game);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
            await DeleteTeamAsync(factory, team.Id);
        }
    }

    private static async Task<Team> CreateTeamAsync(
        TestApiFactory factory,
        string teamName = "Test team",
        string groupCode = "test-group")
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
        var game = new Serious_game
        {
            MaxAantalTeams = 10,
            MaxTeamgrootte = 6
        };
        db.Games.Add(game);
        await db.SaveChangesAsync();

        var team = new Team
        {
            Teamnaam = teamName,
            Groepscode = groupCode,
            game = game.Id
        };

        db.Teams.Add(team);
        await db.SaveChangesAsync();
        return team;
    }

    private static async Task<HttpResponseMessage> JoinTeamAsync(
        HttpClient client,
        Team team)
    {
        return await client.PostAsJsonAsync("/team/login", new
        {
            Teamnaam = team.Teamnaam,
            Groepscode = team.Groepscode
        });
    }

    private static async Task DeleteTeamAsync(
        TestApiFactory factory,
        int teamId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<gameflowDb>();
        var team = await db.Teams.FindAsync(teamId);
        if (team is null)
        {
            return;
        }

        var gameId = team.game;
        db.Teams.Remove(team);
        await db.SaveChangesAsync();

        if (!await db.Teams.AnyAsync(existingTeam => existingTeam.game == gameId))
        {
            var game = await db.Games.FindAsync(gameId);
            if (game is not null)
            {
                db.Games.Remove(game);
                await db.SaveChangesAsync();
            }
        }
    }
}
