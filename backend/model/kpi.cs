

public sealed class KPI
{
    public int Id  {get; set;}

    public required string Naam {get; set;}

    public required string Beschrijving {get; set;}

    public int Waarde {get; set;}

    public required int Supermarkt {get; set;}
}