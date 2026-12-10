using System.ComponentModel.DataAnnotations;

public sealed class UpdateKpiRequest
{
    public int Supermarkt {get; init;}

    public string Naam {get; init;} = string.Empty;

    public int NieuweWaarde {get; init;}
}