# DKR Frankfurt Management System

## Projektbeschreibung
Drogenkonsumraum-Management-System fuer die Stadt Frankfurt am Main.
Verwaltet 4 Einrichtungen: Elbestrasse, Eastside, La Strada, Niddastrasse.

## Tech Stack
- **Backend**: .NET 8.0, Blazor Server
- **Datenbank**: SQL Server (dev: SQLite)
- **Frontend**: Blazor Components, SignalR fuer Echtzeit
- **Sprache**: C#
- **Deployment**: Docker

## Wichtige Befehle
```bash
# Projekt bauen
dotnet build src/DkrFrankfurt.sln

# Projekt starten (Development)
dotnet run --project src/DkrFrankfurt.Web

# Tests ausfuehren
dotnet test src/DkrFrankfurt.sln

# Docker bauen
docker build -t dkr-frankfurt .
```

## Projektstruktur
```
src/
  DkrFrankfurt.Web/          # Blazor Server Webapp
    Pages/                     # Razor Pages
    Components/                # Wiederverwendbare Komponenten
    wwwroot/                   # Statische Dateien
  DkrFrankfurt.Core/          # Business Logic & Datenmodelle
    Models/                    # Entity-Klassen
    Services/                  # Business Services
    Interfaces/                # Service Interfaces
  DkrFrankfurt.Data/          # Datenbankzugriff (EF Core)
    Migrations/                # DB Migrationen
  DkrFrankfurt.Tests/         # Unit & Integration Tests
```

## Fachliche Domaene
- **Klienten**: Anonyme Registrierung mit UUID, keine Klarnamen
- **Sessions**: Konsumvorgaenge mit 30-Minuten-Timer
- **Notfaelle**: Naloxon-Einsaetze, Notarzt-Rufe
- **Einrichtungen**: 4 Standorte in Frankfurt
- **Compliance**: 153 Pflichtfelder nach Frankfurter Standard
- **Export**: KDS 3.0 und TDI 3.0 (EMCDDA) kompatibel
- **Datenschutz**: DSGVO-konform, alle Daten pseudonymisiert

## Coding-Richtlinien
- Sprache im Code: Englisch (Variablen, Klassen, Methoden)
- Sprache in der UI: Deutsch
- Kommentare: Deutsch oder Englisch
- Alle Datenbankfelder muessen DSGVO-konform sein (keine Klarnamen speichern)
- Nullable Reference Types aktiviert
- Async/await fuer alle DB-Zugriffe
