namespace backend.model;

public sealed class TeamMembership
{
    public int TeamId { get; set; }

    public required string IdentityUserId { get; set; }
}
