using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using backend.dtos;

namespace backend.features.auth;

public static class Register
{
    public static void MapRegisterEndpoint(this WebApplication app)
    {
        app.MapPost("/register", async (
            RegisterDto dto,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger(nameof(Register));

            if (!await roleManager.RoleExistsAsync("Team"))
            {
                logger.LogError(
                    "Registration cannot proceed because the Team role does not exist.");

                return Results.Problem(
                    title: "Registratie kan niet worden afgerond.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            var user = new IdentityUser
            {
                UserName = dto.Gebruikersnaam
            };

            var result = await userManager.CreateAsync(user, dto.Wachtwoord);

            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Errors);
            }

            var roleResult = await userManager.AddToRoleAsync(user, "Team");

            if (!roleResult.Succeeded)
            {
                var cleanupResult = await userManager.DeleteAsync(user);
                var roleErrors = string.Join(
                    ", ",
                    roleResult.Errors.Select(error => error.Code));

                if (!cleanupResult.Succeeded)
                {
                    var cleanupErrors = string.Join(
                        ", ",
                        cleanupResult.Errors.Select(error => error.Code));
                    logger.LogError(
                        "Kan de Team role niet toewijzen ({RoleErrors}) of de nieuwe gebruiker verwijderen ({CleanupErrors}).",
                        roleErrors,
                        cleanupErrors);

                    return Results.Problem(
                        title: "Registratie is mislukt en het nieuwe account kon niet worden verwijderd.",
                        statusCode: StatusCodes.Status500InternalServerError);
                }

                logger.LogError(
                    "Kan de Team role niet toewijzen naar een nieuw geregistreerde gebruiker. Identiteit errors: {RoleErrors}",
                    roleErrors);

                return Results.Problem(
                    title: "Registratie kon niet worden afgerond.",
                    statusCode: StatusCodes.Status500InternalServerError);
            }

            return Results.Ok("Gebruiker geregistreerd");
        })
        .AllowAnonymous()
        .RequireRateLimiting("RegistrationRateLimit");
    }
}