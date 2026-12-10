public sealed class Serious_game
{
    public int Id { get; set; }

    public int MaxAantalTeams { get; set; } = int.MaxValue;

    public int MaxTeamgrootte { get; set; } = int.MaxValue;
    public ICollection<Ronde> Rondes { get; set; } = new List<Ronde>();
}