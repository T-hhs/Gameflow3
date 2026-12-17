using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BackendTests;

public sealed class RegisterTest
{
    [Fact]
    public async Task Register_creates_team_role_and_ignores_submitted_role()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();

        try
        {
            var response = await client.PostAsJsonAsync("/register", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = "T3st!Passw0rd-2026",
                Rol = "Admin"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var duplicateResponse = await client.PostAsJsonAsync("/register", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = "T3st!Passw0rd-2026"
            });
            Assert.Equal(HttpStatusCode.BadRequest, duplicateResponse.StatusCode);

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();
            var user = await userManager.FindByNameAsync(userName);

            Assert.NotNull(user);
            Assert.True(await userManager.IsInRoleAsync(user, "Team"));
            Assert.False(await userManager.IsInRoleAsync(user, "Admin"));
        }
        finally
        {
            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task Register_rejects_weak_password_without_creating_user()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userName = TestApiFactory.NewUserName();

        var response = await client.PostAsJsonAsync("/register", new
        {
            Gebruikersnaam = userName,
            Wachtwoord = "weak"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        using var scope = factory.Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();
        Assert.Null(await userManager.FindByNameAsync(userName));
    }

    [Fact]
    public async Task Register_rejects_missing_team_role_without_creating_user()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();
        var teamRole = await roleManager.FindByNameAsync("Team");
        Assert.NotNull(teamRole);

        var deleteRoleResult = await roleManager.DeleteAsync(teamRole);
        Assert.True(
            deleteRoleResult.Succeeded,
            string.Join(", ", deleteRoleResult.Errors.Select(error => error.Code)));

        var userName = TestApiFactory.NewUserName();

        try
        {
            var response = await client.PostAsJsonAsync("/register", new
            {
                Gebruikersnaam = userName,
                Wachtwoord = "T3st!Passw0rd-2026"
            });

            Assert.Equal(
                HttpStatusCode.InternalServerError,
                response.StatusCode);

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();
            Assert.Null(await userManager.FindByNameAsync(userName));
        }
        finally
        {
            var recreatedRole = await roleManager.CreateAsync(new IdentityRole("Team"));
            if (!recreatedRole.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ", recreatedRole.Errors.Select(error => error.Code)));
            }

            await factory.DeleteUserByNameAsync(userName);
        }
    }

    [Fact]
    public async Task Register_limits_requests_per_client_ip()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var userNames = Enumerable.Range(0, 3)
            .Select(_ => TestApiFactory.NewUserName())
            .ToArray();

        try
        {
            foreach (var userName in userNames)
            {
                var response = await client.PostAsJsonAsync("/register", new
                {
                    Gebruikersnaam = userName,
                    Wachtwoord = "T3st!Passw0rd-2026"
                });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            var limitedResponse = await client.PostAsJsonAsync("/register", new
            {
                Gebruikersnaam = TestApiFactory.NewUserName(),
                Wachtwoord = "T3st!Passw0rd-2026"
            });

            Assert.Equal(
                HttpStatusCode.TooManyRequests,
                limitedResponse.StatusCode);
        }
        finally
        {
            foreach (var userName in userNames)
            {
                await factory.DeleteUserByNameAsync(userName);
            }
        }
    }
}