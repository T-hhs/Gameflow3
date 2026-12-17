global using Xunit;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace BackendTests;

public sealed class TestApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }

    public static string NewUserName() => $"test_{Guid.NewGuid():N}";

    public async Task<IdentityUser> CreateUserAsync(
        string role,
        string? userName = null,
        string password = "T3st!Passw0rd-2026")
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();
        var user = new IdentityUser
        {
            UserName = userName ?? NewUserName()
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", createResult.Errors.Select(error => error.Code)));
        }

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            throw new InvalidOperationException(
                string.Join(", ", roleResult.Errors.Select(error => error.Code)));
        }

        return user;
    }

    public async Task<bool> IsInRoleAsync(IdentityUser user, string role)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();
        var storedUser = await userManager.FindByIdAsync(user.Id);

        return storedUser is not null &&
               await userManager.IsInRoleAsync(storedUser, role);
    }

    public async Task DeleteUserByNameAsync(string userName)
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();
        var user = await userManager.FindByNameAsync(userName);

        if (user is null)
        {
            return;
        }

        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(error => error.Code)));
        }
    }
}
