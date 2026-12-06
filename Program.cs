using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Helpdesk")
    ?? throw new InvalidOperationException("Set the Helpdesk connection string.");
builder.Services.AddDbContext<HelpdeskDb>(options => options.UseSqlServer(connection));
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<HelpdeskDb>().Database.EnsureCreatedAsync();
}
app.Run();

