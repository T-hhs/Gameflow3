using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using backend.dtos;

namespace backend.features.auth;

public static class Login
{
    public static void MapLoginEndpoint(this WebApplication app)
    {
        app.MapPost("/login", async (
            LoginDto dto, SignInManager<IdentityUser> signInManager) =>
        {
            var result = await signInManager.PasswordSignInAsync(
                dto.Gebruikersnaam,
                dto.Wachtwoord,
                false,
                true);
            
            if (!result.Succeeded)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(new { message = "Succesvol ingelogd." });
        })
        .AllowAnonymous()
        .RequireRateLimiting("LoginRateLimit");

        //Bekijkt welke gebruiker is ingelogd en welke gebruikersnaam en rol diegene heeft.
        app.MapGet("/me", (ClaimsPrincipal user) =>
        {
            if (user.Identity?.IsAuthenticated != true)
            {
                return Results.Unauthorized();
            }

            var roles = user.FindAll(ClaimTypes.Role)
                .Select(claim => claim.Value)
                .Distinct()
                .ToArray();

            return Results.Ok(new
            {
                gebruikersnaam = user.Identity.Name,
                rollen = roles
            });
        })
        .RequireAuthorization();

        //Uitloggen van de game
        app.MapPost("/logout", async (
            SignInManager<IdentityUser> signInManager) =>
        {
            await signInManager.SignOutAsync();
            return Results.Ok(new { message = "Succesvol uitgelogd." });
        })
        .RequireAuthorization();
    }
}