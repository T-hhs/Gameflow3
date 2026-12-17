using System.ComponentModel.DataAnnotations;

public sealed class CreateKpiRequest
{
    [StringLength(50, MinimumLength = 3)]
    public string Naam {get; init;} = string.Empty;

    [StringLength(256, MinimumLength = 10)]
    public string Beschrijving {get; init;} = string.Empty;

    public int Waarde {get; init;}

    public int supermarkt {get; init;}
}