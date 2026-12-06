using Xunit;

public sealed class TicketTests
{
    private readonly Ticket ticket = new() { Title = "VPN issue", Description = "Cannot connect." };

    [Fact]
    public void NewTicketStartsOpen()
    {
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.Assignee);
        Assert.Null(ticket.Resolution);
    }

    [Fact]
    public void AssigningOpenTicketStartsWork()
    {
        Assert.True(ticket.TryAssign(" Alex "));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal("Alex", ticket.Assignee);
        Assert.False(ticket.TryAssign("Sam"));
        Assert.Equal("Alex", ticket.Assignee);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void AssigningRequiresAnAssignee(string? assignee)
    {
        Assert.False(ticket.TryAssign(assignee));
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.Assignee);
    }

    [Fact]
    public void OpenTicketCannotBeResolved()
    {
        Assert.False(ticket.TryResolve("Fixed the VPN configuration."));
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.Resolution);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ResolvingRequiresANote(string? note)
    {
        Assert.True(ticket.TryAssign("Alex"));
        Assert.False(ticket.TryResolve(note));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Null(ticket.Resolution);
    }

    [Fact]
    public void ResolvingInProgressTicketStoresTheNote()
    {
        Assert.True(ticket.TryAssign("Alex"));
        Assert.True(ticket.TryResolve(" VPN restored. "));
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal("VPN restored.", ticket.Resolution);
        Assert.False(ticket.TryResolve("Different note."));
        Assert.Equal("VPN restored.", ticket.Resolution);
    }

    [Fact]
    public void AssignmentAndResolutionEnforceTheirLengthLimits()
    {
        Assert.False(ticket.TryAssign(new string('a', 81)));
        Assert.True(ticket.TryAssign(new string('a', 80)));
        Assert.False(ticket.TryResolve(new string('r', 1001)));
        Assert.True(ticket.TryResolve(new string('r', 1000)));
    }
}
