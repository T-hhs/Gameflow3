using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using backend.model;

namespace backend.data;

public class gameflowDb : IdentityDbContext<IdentityUser>
{
    public gameflowDb(DbContextOptions<gameflowDb> options) : base(options)
    {}
    public DbSet<Team> Teams => Set<Team>();

    public DbSet<Serious_game> Games => Set<Serious_game>();

    public DbSet<Supermarkt> Supermarkt => Set<Supermarkt>();

    public DbSet<KPI> Kpis => Set<KPI>();

    public DbSet<Doel> Doelen => Set<Doel>();

    public DbSet<TeamMembership> TeamMemberships => Set<TeamMembership>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TeamMembership>(entity =>
        {
            entity.HasKey(membership => new
            {
                membership.TeamId,
                membership.IdentityUserId
            });

            entity.HasIndex(membership => membership.IdentityUserId)
                .IsUnique();

            entity.HasOne<Team>()
                .WithMany()
                .HasForeignKey(membership => membership.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(membership => membership.IdentityUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}