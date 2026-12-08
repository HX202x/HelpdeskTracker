# Helpdesk Tracker

[Live-Demo auf Render öffnen](https://helpdesk-tracker.onrender.com/)

Eine Demo-Anwendung mit ASP.NET Core Razor Pages zum Erfassen und Bearbeiten interner Support-Tickets. Sie verwendet C#, Entity Framework Core und SQL Server.

## Lokal starten

Installiere das .NET 10 SDK und starte eine lokale SQL-Server-Instanz. Setze die Verbindungszeichenfolge in PowerShell und starte die Anwendung aus diesem Verzeichnis.

```powershell
$env:ConnectionStrings__Helpdesk = 'Server=(localdb)\MSSQLLocalDB;Database=HelpdeskTrackerDemo;Integrated Security=true;TrustServerCertificate=true'
dotnet run --no-launch-profile --urls http://localhost:5055
```

Öffne http://localhost:5055. Das Beispiel verwendet SQL Server LocalDB unter Windows. Für eine andere SQL-Server-Instanz kannst du deren Verbindungszeichenfolge über dieselbe Umgebungsvariable setzen. Beim ersten Start legt die Anwendung das Schema mit `EnsureCreated` von EF Core an. Verwende dafür eine eigene Demo-Datenbank.

## Demo-Ablauf

1. Erstelle ein Ticket mit dem Titel „VPN-Verbindung schlägt fehl“ und wähle die Priorität **High**.
2. Weise es Alex zu. Der Status wechselt zu **In progress**.
3. Schließe das Ticket mit einer kurzen Lösungsnotiz ab.
4. Filtere nach **Resolved** und prüfe beim lokalen Start mit SQL Server, ob das Ticket nach einem Neustart weiterhin angezeigt wird.

Verwende für die Demo fiktive Daten. Die Anwendung verfügt über keine eigene Anmeldung oder rollenbasierte Zugriffskontrolle.

## Unit-Tests ausführen

```powershell
dotnet test tests/HelpdeskTracker.Tests.csproj --filter 'Category!=Integration'
```

Die Tests prüfen die Ticketzuweisung, das Abschließen von Tickets und unzulässige Statuswechsel. Sie benötigen keinen SQL Server.

## SQL-Server-Integrationstest ausführen

Starte SQL Server LocalDB und führe den folgenden Befehl im Hauptverzeichnis des Repositorys aus.

```powershell
dotnet test tests/HelpdeskTracker.Tests.csproj --filter 'Category=Integration'
```

Der Test legt per HTTP ein Ticket an, startet die Anwendung neu und prüft, ob das Ticket weiterhin auf der Seite angezeigt wird und in der Datenbank vorhanden ist. Er erstellt dafür eine eigene Testdatenbank und löscht sie am Ende. Setze für eine andere SQL-Server-Instanz die Umgebungsvariable `HELPDESK_TEST_SQL` auf die Verbindungszeichenfolge eines Kontos, das Testdatenbanken erstellen und löschen darf.

Azure Pipelines führt die Unit-Tests auf einem gehosteten Agent aus.

## Demo auf Azure bereitstellen

1. Erstelle eine Web-App in Azure App Service unter Linux mit der .NET 10-Laufzeit und eine separate, leere Azure SQL-Datenbank. Prüfe vor dem Erstellen die gewählten Tarife, da Kosten anfallen können.
2. Hinterlege die Azure SQL-Verbindungszeichenfolge in App Service unter `ConnectionStrings__Helpdesk`. Verwende ein Konto, das in der Demo-Datenbank Tabellen erstellen sowie Daten lesen und schreiben darf. Speichere die Anmeldedaten in den Anwendungseinstellungen von App Service. Wenn du den öffentlichen Endpunkt des SQL-Servers verwendest, erlaube in der Firewall die ausgehenden IP-Adressen der Web-App.
3. Erstelle in GitHub die Umgebung `azure-demo`. Setze die Variable `AZURE_WEBAPP_NAME` auf den Namen der App-Service-Ressource. Richte eine Azure-Identität mit Bereitstellungsrechten für die Web-App und einem Verbundnachweis für die GitHub-Umgebung `azure-demo` ein. Hinterlege die zugehörigen Kennungen als Umgebungsgeheimnisse `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` und `AZURE_SUBSCRIPTION_ID`.
4. Starte in GitHub Actions den Workflow **Deploy to Azure App Service** für `main`. Öffne die URL des App Service, erstelle ein fiktives Ticket und prüfe nach einem Neustart, ob es weiterhin in der Liste steht.

Aktiviere vor der Online-Bereitstellung die Authentifizierung in App Service oder beschränke den Zugriff auf die Demo. Verwende fiktive Daten.

- [Azure-Bereitstellung mit OpenID Connect konfigurieren](https://learn.microsoft.com/en-us/azure/app-service/deploy-github-actions?tabs=openid)
- [Anwendungseinstellungen in App Service konfigurieren](https://learn.microsoft.com/en-us/azure/app-service/configure-common)
- [Ausgehende IP-Adressen von App Service ermitteln](https://learn.microsoft.com/en-us/azure/app-service/overview-inbound-outbound-ips)

## Kostenlose Render-Demo bereitstellen

Erstelle in Render einen Web Service aus diesem öffentlichen Repository. Wähle Docker als Laufzeit und **Free** als Instanztyp. Setze in der Dienstumgebung `Demo__UseSqlite=true`. Der Container lauscht auf Port 10000. Alle Besucher teilen sich dieselben Demo-Daten. Bei einem Neustart oder einer erneuten Bereitstellung können die Daten verloren gehen. Verwende ausschließlich fiktive Tickets.
