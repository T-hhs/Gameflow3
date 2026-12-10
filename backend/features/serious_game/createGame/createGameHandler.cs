using Microsoft.EntityFrameworkCore;
using backend.data;

public static class CreateGameHandler
{
    public static async Task<IResult> CreateGameHandle(
        CreateGameRequest request,
        gameflowDb db,
        CancellationToken cancellationToken)
    {
        var game = new Serious_game
        {
            MaxAantalTeams = request.MaxAantalTeams,
            MaxTeamgrootte = request.MaxTeamgrootte
        };

        db.Games.Add(game);
        await db.SaveChangesAsync(cancellationToken);

        var response = new GameResponse(
            game.Id,
            game.MaxAantalTeams,
            game.MaxTeamgrootte);

        return TypedResults.CreatedAtRoute(
            response,
            routeName: "GetGame",
            routeValues: new { id = game.Id });
    }
}
