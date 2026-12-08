using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<HelpdeskDb>((services, options) =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    if (configuration.GetValue<bool>("Demo:UseSqlite"))
    {
        var path = Path.Combine(Path.GetTempPath(), "helpdesk-render-demo.db");
        options.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder { DataSource = path }.ToString());
        return;
    }

    var connection = configuration.GetConnectionString("Helpdesk")
        ?? throw new InvalidOperationException("Set the Helpdesk connection string.");
    options.UseSqlServer(connection);
});
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<HelpdeskDb>().Database.EnsureCreatedAsync();
}
app.Run();

public partial class Program { }
