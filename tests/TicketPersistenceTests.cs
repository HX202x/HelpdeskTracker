using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

public sealed class TicketPersistenceTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task CreatedTicketSurvivesApplicationRestart()
    {
        var connection = new SqlConnectionStringBuilder(
            Environment.GetEnvironmentVariable("HELPDESK_TEST_SQL")
            ?? @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true")
        {
            InitialCatalog = $"HelpdeskTrackerTest_{Guid.NewGuid():N}",
            Pooling = false
        }.ConnectionString;

        var options = new DbContextOptionsBuilder<HelpdeskDb>().UseSqlServer(connection).Options;
        await using var database = new HelpdeskDb(options);
        var started = false;

        try
        {
            const string title = "VPN connection fails";
            const string description = "Cannot connect from the office.";
            await using (var app = new TestApplication(connection))
            {
                using var client = app.CreateClient(new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false
                });
                started = true;
                var html = await client.GetStringAsync("/");
                var token = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
                Assert.True(token.Success, "The ticket form must provide an antiforgery token.");

                using var form = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["__RequestVerificationToken"] = WebUtility.HtmlDecode(token.Groups[1].Value),
                    ["Input.Title"] = title,
                    ["Input.Description"] = description,
                    ["Input.Priority"] = nameof(Priority.High)
                });
                using var response = await client.PostAsync("/?handler=Create", form);
                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            }

            await using var restartedApp = new TestApplication(connection);
            using var restartedClient = restartedApp.CreateClient();
            var ticketList = await restartedClient.GetStringAsync("/?Status=Open");
            Assert.Contains(title, ticketList);

            var ticket = await database.Tickets.AsNoTracking().SingleAsync();
            Assert.Equal(title, ticket.Title);
            Assert.Equal(description, ticket.Description);
            Assert.Equal(Priority.High, ticket.Priority);
            Assert.Equal(TicketStatus.Open, ticket.Status);
        }
        finally
        {
            if (started)
                await database.Database.EnsureDeletedAsync();
        }
    }

    private sealed class TestApplication(string connection) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Helpdesk"] = connection
                }));
        }
    }
}
