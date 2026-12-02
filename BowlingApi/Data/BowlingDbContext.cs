using Microsoft.EntityFrameworkCore;

namespace BowlingApi.Data;

public class BowlingDbContext : DbContext
{
    public BowlingDbContext(DbContextOptions<BowlingDbContext> options) : base(options) { }

    public DbSet<GameSession> GameSessions => Set<GameSession>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Turn> Turns => Set<Turn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameSession>(e =>
        {
            e.HasKey(g => g.GameSessionId);
            e.Property(g => g.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<Player>(e =>
        {
            e.HasKey(p => p.PlayerId);
            e.Property(p => p.Name).HasMaxLength(50).IsRequired();
            e.HasOne(p => p.GameSession)
             .WithMany(g => g.Players)
             .HasForeignKey(p => p.GameSessionId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(p => new { p.GameSessionId, p.TurnOrder }).IsUnique();
        });

        modelBuilder.Entity<Turn>(e =>
        {
            // Composite key: one row per player per frame
            e.HasKey(t => new { t.GameSessionId, t.PlayerId, t.TurnId });
            e.Property(t => t.TurnId).HasMaxLength(3);
            e.Property(t => t.ScoreText).HasMaxLength(20);
            e.HasIndex(t => new { t.GameSessionId, t.PlayerId, t.TurnNumber }).IsUnique();

            e.HasOne<GameSession>()
             .WithMany(g => g.Turns)
             .HasForeignKey(t => t.GameSessionId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Player)
             .WithMany(p => p.Turns)
             .HasForeignKey(t => t.PlayerId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}