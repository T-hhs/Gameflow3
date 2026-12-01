using Microsoft.AspNetCore.Identity;

namespace backend.features.auth;

public static class RoleManagement
{
    public static void MapRoleManagementEndpoints(this WebApplication app)
    {
        app.MapPost("/admin/users/{userName}/spelleider", async (
            string userName,
            UserManager<IdentityUser> userManager) =>
        {
            var user = await userManager.FindByNameAsync(userName);
            if (user is null)
            {
                return Results.NotFound("Gebruiker niet gevonden.");
            }

            if (await userManager.IsInRoleAsync(user, "Spelleider"))
            {
                return Results.Ok("Gebruiker heeft al de rol Spelleider.");
            }

            var result = await userManager.AddToRoleAsync(user, "Spelleider");
            if (!result.Succeeded)
            {
                return Results.BadRequest(result.Errors);
            }

            return Results.Ok("Rol Spelleider toegewezen.");
        })
        .RequireAuthorization("AdminPolicy");
    }
}
