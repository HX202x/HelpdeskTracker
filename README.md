# Helpdesk Tracker

An ASP.NET Core Razor Pages demo for logging and resolving internal support tickets. It uses C#, EF Core and SQL Server.

## Run locally

Install the .NET 10 SDK and start a local SQL Server instance. Set the connection string in PowerShell, then run the app from this directory.

```powershell
$env:ConnectionStrings__Helpdesk = 'Server=(localdb)\MSSQLLocalDB;Database=HelpdeskTrackerDemo;Integrated Security=true;TrustServerCertificate=true'
dotnet run --no-launch-profile --urls http://localhost:5055
```

Open http://localhost:5055. The example uses Windows SQL Server LocalDB. For another SQL Server instance, supply its connection string through the same environment variable. The app creates the schema on first launch using EF Core EnsureCreated, so use a dedicated demo database.

## Demo

1. Create a high-priority ticket titled "VPN connection fails."
2. Assign it to Alex. Its status changes to In progress.
3. Resolve it with a short resolution note.
4. Filter by Resolved and confirm that the ticket is still visible after restarting the app.

Run this demo locally with fictional data. It has no sign-in or role-based access.

## Run the unit tests

```powershell
dotnet test tests/HelpdeskTracker.Tests.csproj
```

The tests cover ticket assignment, resolution, and invalid transitions. They run without SQL Server.
