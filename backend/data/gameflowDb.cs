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

    public DbSet<Keuze> Keuzes => Set<Keuze>();

    public DbSet<TeamKeuze> TeamKeuzes => Set<TeamKeuze>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Serious_game>(entity =>
        {
            entity.Property(game => game.MaxAantalTeams)
                .HasDefaultValue(int.MaxValue);
            entity.Property(game => game.MaxTeamgrootte)
                .HasDefaultValue(int.MaxValue);
        });

        modelBuilder.Entity<Team>()
            .HasIndex(team => team.game);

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

        modelBuilder.Entity<Ronde>(entity =>
        {
            entity.HasKey(ronde => ronde.Id);

            entity.HasOne(ronde => ronde.Game)
                .WithMany(game => game.Rondes)
                .HasForeignKey(ronde => ronde.GameId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(ronde => new
            {
                ronde.GameId,
                ronde.RondeNummer
            }).IsUnique();
        });

        modelBuilder.Entity<TeamKeuze>(entity =>
        {
            entity.HasKey(tk => tk.Id);

            entity.HasOne(tk => tk.Team)
            .WithMany()
            .HasForeignKey(tk => tk.TeamId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(tk => tk.Ronde)
            .WithMany()
            .HasForeignKey(tk => tk.RondeId)
            .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(tk => tk.Keuze)
            .WithMany()
            .HasForeignKey(tk => tk.KeuzeId)
            .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public DbSet<Ronde> Rondes => Set<Ronde>();
}