using Microsoft.EntityFrameworkCore;

namespace Mission10_Clement.Data;

/// <summary>EF Core context for the BowlingLeague SQLite database (Bowlers and Teams).</summary>
public class BowlingLeagueContext : DbContext
{
    public BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options)
        : base(options) { }

    public DbSet<Bowler> Bowlers { get; set; }
    public DbSet<Team> Teams { get; set; }

    /// <summary>Configures the relationship between Bowler and Team.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bowler>()
            .HasOne(b => b.Team)
            .WithMany()
            .HasForeignKey(b => b.TeamID);
    }
}
