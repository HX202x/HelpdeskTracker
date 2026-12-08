# Helpdesk Tracker

[Open the live demo on Render](https://helpdesk-tracker.onrender.com/)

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
dotnet test tests/HelpdeskTracker.Tests.csproj --filter 'Category!=Integration'
```

The tests cover ticket assignment, resolution, and invalid transitions. They run without SQL Server.

## Run the SQL Server integration test

Start SQL Server LocalDB and run this from the repository root:

```powershell
dotnet test tests/HelpdeskTracker.Tests.csproj --filter 'Category=Integration'
```

The test submits a ticket over HTTP, restarts the application host, and confirms that the ticket is still in the page and the database. It creates a unique test database and removes it when finished. To use a different SQL Server instance, set the `HELPDESK_TEST_SQL` environment variable to a connection string for an account authorized to create and drop test databases.

The Azure pipeline runs the unit tests on its hosted agent.

## Deploy the demo to Azure

1. Create a Linux Azure App Service with the .NET 10 runtime and a dedicated, empty Azure SQL Database. Review the selected plans before creating resources, as Azure can charge for them.
2. In App Service, set the application setting `ConnectionStrings__Helpdesk` to the Azure SQL connection string. Use an account that can create tables in the demo database and read and write its data. Keep credentials in App Service settings. If using the SQL server's public endpoint, configure firewall rules for your app's outbound IP addresses.
3. In GitHub, create an environment named `azure-demo` and set its variable `AZURE_WEBAPP_NAME` to the App Service resource name. Configure an Azure deployment identity with a federated credential for this repository's `azure-demo` environment and permission to deploy to the web app. Put its identifiers in the environment secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, and `AZURE_SUBSCRIPTION_ID`.
4. In GitHub Actions, run **Deploy to Azure App Service** from `main`. Open the App Service URL, create a fictional ticket, restart the App Service, and check that the ticket is still in the list.

The application has no sign-in of its own. Enable App Service authentication or restrict access to the demo before making it available online. Use fictional data.

- [Configure Azure deployment with OpenID Connect](https://learn.microsoft.com/en-us/azure/app-service/deploy-github-actions?tabs=openid)
- [Configure App Service application settings](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
- [Find App Service outbound IP addresses](https://learn.microsoft.com/en-us/azure/app-service/overview-inbound-outbound-ips)

## Run the free Render demo

Create a Render Web Service from this public repository, using the Docker runtime and the Free instance type. Set `Demo__UseSqlite=true` in the service environment. The container listens on port 10000. Use fictional tickets only. Demo data is shared across visitors and can reset when the service restarts or redeploys.
