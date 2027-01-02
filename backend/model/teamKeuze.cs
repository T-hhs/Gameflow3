public sealed class TeamKeuze
{
    public int Id { get; set; }
    public int TeamId { get; set; }
    public int RondeId { get; set; }
    public int KeuzeId { get; set; }
    public DateTime GemaaktOp { get; set; } = DateTime.UtcNow;
    public Team Team { get; set; } = null!;
    public Ronde Ronde { get; set; } = null!;
    public Keuze Keuze { get; set; } = null!;
}