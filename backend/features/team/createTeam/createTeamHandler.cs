using System.Data;
using Microsoft.EntityFrameworkCore;
using backend.data;

public static class CreateTeamHandler
{
    public static async Task<IResult> CreateTeamHandle(
        CreateTeamRequest request, gameflowDb db, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            cancellationToken);

        var game = await db.Games
            .FirstOrDefaultAsync(game => game.Id == request.game, cancellationToken);

        if (game is null)
        {
            return TypedResults.BadRequest("No such game found");
        }

        var teamCount = await db.Teams
            .CountAsync(team => team.game == game.Id, cancellationToken);
        if (teamCount >= game.MaxAantalTeams)
        {
            return TypedResults.Conflict(
                "Het maximumaantal teams voor dit spel is bereikt.");
        }

        var team = new Team
        {
            Groepscode = request.Groepscode,
            Teamnaam = request.Teamnaam,
            game = game.Id
        };
        
        db.Teams.Add(team);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var response = new CreateTeamResponse(team.Id, team.Groepscode, team.Teamnaam);

        return TypedResults.CreatedAtRoute(
            response,
            routeName: "TeamLogin",
            routeValues: new LoginRequest(team.Groepscode, team.Teamnaam));
    }
}
