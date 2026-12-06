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
    public TicketStatus Status { get; set; }
    [MaxLength(80)] public string? Assignee { get; set; }
    [MaxLength(1000)] public string? Resolution { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    [Timestamp] public byte[] Version { get; set; } = [];
}

public sealed class HelpdeskDb(DbContextOptions<HelpdeskDb> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
}

