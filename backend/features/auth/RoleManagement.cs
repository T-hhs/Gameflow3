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

            // Controleer of de gebruiker al Spelleider is
            if (!await userManager.IsInRoleAsync(user, "Spelleider"))
            {
                var addResult =
                await userManager.AddToRoleAsync(user, "Spelleider");
                
                if (!addResult.Succeeded)
                {
                    return Results.BadRequest(addResult.Errors);
                }
            }
            
            // Verwijder de oude rollen
            var huidigeRollen = await userManager.GetRolesAsync(user);
            
            var teVerwijderenRollen = huidigeRollen
            .Where(rol => rol != "Spelleider")
            .ToArray();
            
            if (teVerwijderenRollen.Length > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(
                    user,
                    teVerwijderenRollen);
                    
                    if (!removeResult.Succeeded)
                    {
                        return Results.BadRequest(removeResult.Errors);
                    }
            }
            
            return Results.Ok("Gebruiker heeft nu alleen de rol Spelleider.");
        })
        .RequireAuthorization("AdminPolicy");
    }
}
