public class Ronde 
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public int RondeNummer { get; set; }
    public string Seizoen { get; set; } = string.Empty;
    public int Tijdsduur { get; set; }
    public string Status { get; set; } = "Gepland";
    public DateTime? StartTijd { get; set; }
    public DateTime? EindTijd { get; set; }
    public Serious_game Game { get; set; } = null!;
}