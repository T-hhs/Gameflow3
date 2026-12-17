using System.ComponentModel.DataAnnotations;

public sealed class CreateGameRequest
{
    [Range(1, int.MaxValue)]
    public int MaxAantalTeams { get; init; }

    [Range(2, int.MaxValue)]
    public int MaxTeamgrootte { get; init; }
}
