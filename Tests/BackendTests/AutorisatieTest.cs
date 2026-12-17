using System.Net;
using System.Net.Http.Json;

namespace BackendTests;

public sealed class AutorisatieTest
{
    [Fact]
    public async Task TeamKanGebruikerNietPromotenTotSpelleider()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var teamGebruikersnaam = TestApiFactory.NewUserName();
        var targetGebruikersnaam = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";

        var teamUser = await factory.CreateUserAsync(
            "Team",
            teamGebruikersnaam,
            password);
        var targetUser = await factory.CreateUserAsync("Team", targetGebruikersnaam);

        try
        {
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = teamGebruikersnaam,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var promotionResponse = await client.PostAsync(
                $"/admin/users/{targetGebruikersnaam}/spelleider",
                content: null);

            Assert.Equal(
                HttpStatusCode.Forbidden,
                promotionResponse.StatusCode);
            Assert.False(await factory.IsInRoleAsync(targetUser, "Spelleider"));
        }
        finally
        {
            await factory.DeleteUserByNameAsync(teamGebruikersnaam);
            await factory.DeleteUserByNameAsync(targetGebruikersnaam);
        }
    }

    [Fact]
    public async Task AdminKanTeamlidPromotenTotSpelleider()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var adminGebruikersnaam = TestApiFactory.NewUserName();
        var targetGebruikersnaam = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";

        await factory.CreateUserAsync("Admin", adminGebruikersnaam, password);
        var targetUser = await factory.CreateUserAsync("Team", targetGebruikersnaam);

        try
        {
            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = adminGebruikersnaam,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var promotionResponse = await client.PostAsync(
                $"/admin/users/{targetGebruikersnaam}/spelleider",
                content: null);

            Assert.Equal(HttpStatusCode.OK, promotionResponse.StatusCode);
            Assert.True(await factory.IsInRoleAsync(targetUser, "Spelleider"));
        }
        finally
        {
            await factory.DeleteUserByNameAsync(adminGebruikersnaam);
            await factory.DeleteUserByNameAsync(targetGebruikersnaam);
        }
    }
}