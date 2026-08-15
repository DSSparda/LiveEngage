using Microsoft.EntityFrameworkCore;
using LiveEngage.Models;

namespace LiveEngage.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<ClassroomSession> ClassroomSessions { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Poll> Polls { get; set; }
    public DbSet<PollOption> PollOptions { get; set; }
    public DbSet<PollVote> PollVotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Unique access codes
        modelBuilder.Entity<ClassroomSession>()
            .HasIndex(s => s.AccessCode)
            .IsUnique();
        
        // A user can vote only once per poll
        modelBuilder.Entity<PollVote>()
            .HasIndex(v => new { v.PollId, v.UserId })
            .IsUnique();
    }
}