using System.ComponentModel.DataAnnotations;

public sealed class CreateSmRequest
{
    [StringLength(50, MinimumLength = 3)]
    public string Naam {get; init;} = string.Empty;

    public required StartScenario scenario {get; init;}

    public int team {get; init;}
}