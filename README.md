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

