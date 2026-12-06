using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

public sealed class IndexModel(HelpdeskDb db) : PageModel
{
    public List<Ticket> Tickets { get; private set; } = [];
    [BindProperty(SupportsGet = true)] public TicketStatus? Status { get; set; }
    [BindProperty] public TicketInput Input { get; set; } = new();

    public Task OnGetAsync() => LoadAsync();

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadAsync();
            return Page();
        }

        db.Tickets.Add(new Ticket
        {
            Title = Input.Title.Trim(),
            Description = Input.Description.Trim(),
            Priority = Input.Priority
        });
        await db.SaveChangesAsync();
        return RedirectToPage();
    }

    public Task<IActionResult> OnPostAssignAsync(int id, string? assignee) =>
        UpdateAsync(id, TicketStatus.Open, assignee, 80);

    public Task<IActionResult> OnPostResolveAsync(int id, string? resolution) =>
        UpdateAsync(id, TicketStatus.InProgress, resolution, 1000);

    private async Task<IActionResult> UpdateAsync(int id, TicketStatus expected, string? value, int limit)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null)
            return NotFound();

        if (ticket.Status != expected || string.IsNullOrWhiteSpace(value) || value.Trim().Length > limit)
        {
            ModelState.AddModelError(string.Empty, "Check the ticket status and enter a valid value.");
            await LoadAsync();
            return Page();
        }

        if (expected == TicketStatus.Open)
        {
            ticket.Assignee = value.Trim();
            ticket.Status = TicketStatus.InProgress;
        }
        else
        {
            ticket.Resolution = value.Trim();
            ticket.Status = TicketStatus.Resolved;
        }

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty, "This ticket changed. Review its current status and try again.");
            await LoadAsync();
            return Page();
        }

        return RedirectToPage();
    }

    private async Task LoadAsync()
    {
        var query = db.Tickets.AsNoTracking();
        if (Status.HasValue)
            query = query.Where(ticket => ticket.Status == Status.Value);
        Tickets = await query.OrderByDescending(ticket => ticket.Id).ToListAsync();
    }

    public sealed class TicketInput
    {
        [Required, StringLength(120)] public string Title { get; set; } = "";
        [Required, StringLength(2000)] public string Description { get; set; } = "";
        [EnumDataType(typeof(Priority))] public Priority Priority { get; set; } = Priority.Normal;
    }
}

