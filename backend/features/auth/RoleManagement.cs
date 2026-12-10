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

            //Voorkom dat de enige Admin zijn rechten verliest.
            if (await userManager.IsInRoleAsync(user, "Admin"))
            {
                return Results.Conflict("Een Admin-account kan niet via dit endpoint worden gewijzigd.");
            }

            //Verwijder de Team-rol als die bestaat.
            if (await userManager.IsInRoleAsync(user, "Team"))
            {
                var removeResult = await userManager.RemoveFromRoleAsync(user, "Team");

                if (!removeResult.Succeeded)
                {
                    return Results.BadRequest(removeResult.Errors);
                }
            }
            
            //Controleer of de gebruiker al een spelleider is.
            if (await userManager.IsInRoleAsync(user, "Spelleider"))
            {
                return Results.Ok("Gebruiker heeft al de rol Spelleider.");
            }

            //Voeg de rol spelleider toe.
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
