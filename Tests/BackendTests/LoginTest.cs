using System.Net;
using System.Net.Http.Json;

namespace BackendTests;

public sealed class LoginTest
{
    [Fact]
    public async Task Login_me_and_logout_manage_identity_cookie()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();
        const string password = "T3st!Passw0rd-2026";

        await factory.CreateUserAsync("Team", userName, password);

        try
        {
            var unauthenticatedResponse = await client.GetAsync("/me");
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedResponse.StatusCode);

            var loginResponse = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = password
            });
            Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

            var meResponse = await client.GetAsync("/me");
            Assert.Equal(HttpStatusCode.OK, meResponse.StatusCode);
            var me = await meResponse.Content.ReadFromJsonAsync<MeResponse>();
            Assert.NotNull(me);
            Assert.Equal(userName, me.Gebruikersnaam);
            Assert.Contains("Team", me.Rollen);

            var logoutResponse = await client.PostAsync("/logout", content: null);
            Assert.Equal(HttpStatusCode.OK, logoutResponse.StatusCode);

            var afterLogoutResponse = await client.GetAsync("/me");
            Assert.Equal(
                HttpStatusCode.Unauthorized,
                afterLogoutResponse.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task Login_rejects_invalid_password()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();

        await factory.CreateUserAsync("Team", userName);

        try
        {
            var response = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = "incorrect"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task Login_limits_requests_per_client_ip()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var response = await client.PostAsJsonAsync("/login", new
            {
                Gebruikersnaam = TestApiFactory.NewUserName(),
                Wachtwoord = "incorrect"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        var limitedResponse = await client.PostAsJsonAsync("/login", new
        {
            Gebruikersnaam = TestApiFactory.NewUserName(),
            Wachtwoord = "incorrect"
        });

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            limitedResponse.StatusCode);
    }

    private sealed record MeResponse(string Gebruikersnaam, string[] Rollen);
}