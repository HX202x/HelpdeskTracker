using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

public enum Priority { Low, Normal, High }
public enum TicketStatus { Open, InProgress, Resolved }

public sealed class Ticket
{
    public int Id { get; set; }
    [MaxLength(120)] public required string Title { get; set; }
    [MaxLength(2000)] public required string Description { get; set; }
    public Priority Priority { get; set; }
    public TicketStatus Status { get; private set; } = TicketStatus.Open;
    [MaxLength(80)] public string? Assignee { get; private set; }
    [MaxLength(1000)] public string? Resolution { get; private set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    [Timestamp] public byte[] Version { get; set; } = [];

    public bool TryAssign(string? assignee)
    {
        if (Status != TicketStatus.Open || string.IsNullOrWhiteSpace(assignee) || assignee.Trim().Length > 80)
            return false;

        Assignee = assignee.Trim();
        Status = TicketStatus.InProgress;
        return true;
    }

    public bool TryResolve(string? resolution)
    {
        if (Status != TicketStatus.InProgress || string.IsNullOrWhiteSpace(resolution) || resolution.Trim().Length > 1000)
            return false;

        Resolution = resolution.Trim();
        Status = TicketStatus.Resolved;
        return true;
    }
}

public sealed class HelpdeskDb(DbContextOptions<HelpdeskDb> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (Database.IsSqlite())
            modelBuilder.Entity<Ticket>().Property(ticket => ticket.Version).ValueGeneratedNever();
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        if (Database.IsSqlite())
        {
            foreach (var entry in ChangeTracker.Entries<Ticket>()
                .Where(entry => entry.State is EntityState.Added or EntityState.Modified))
            {
                entry.Entity.Version = Guid.NewGuid().ToByteArray();
            }
        }

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}

