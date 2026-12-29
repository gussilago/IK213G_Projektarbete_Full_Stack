# CVSite

# English

A group project for IK213G (Full-Stack System Development) at Örebro University. Users can create CV profiles, share projects and send messages.

## Run the submission from the ZIP

1. Extract the whole ZIP to a writable local folder and open `CVSite.sln` in Visual Studio.
2. Use Windows, Visual Studio 2026 with ASP.NET and web development, .NET 10 SDK (10.0.203 or a later .NET 10 SDK), and SQL Server 2025 Express LocalDB (17.x or a compatible later version).
3. Keep `CVSite_Submission.mdf` and `CVSite_Submission_log.ldf` together in `CVSite.Web/App_Data`. The submission opens this database automatically. You can start it with the included data right away.
4. Set `CVSite.Web` as the startup project, select the `https` profile and press Ctrl+F5. Open https://localhost:7169 if the browser does not open.
5. Use the test accounts below. Compare Jordan's private CV before and after signing in, then try the project catalogue, search, Messages and the XML download under My profile.

The commands below are for the development copy. The submission ZIP already has its own database. Skip the migration and seed commands when using it.

## Getting started for development

You need Windows, Visual Studio 2026 with the ASP.NET and web development workload, SQL Server Express LocalDB and a stable .NET 10 SDK (10.0.203 or a compatible later .NET 10 SDK).

Clone the repository in GitHub Desktop and open `CVSite.sln` in Visual Studio.

Run these commands in a terminal from the repository folder:

```powershell
dotnet restore CVSite.sln
dotnet tool restore
dotnet ef database update --project CVSite.Data --startup-project CVSite.Web
dotnet run --project CVSite.Web --launch-profile https -- --seed-demo-data
```

The last command adds demonstration data to the local development database. It preserves existing data.

Set `CVSite.Web` as the startup project, select the HTTPS launch profile and press Ctrl+F5. Alternatively:

```powershell
dotnet run --project CVSite.Web --launch-profile https
```

The application normally runs at https://localhost:7169. NuGet packages and the local EF Core tool (10.0.16) are restored by the commands above. No npm installation is needed.

Each developer has a local database, `CVSite_Development`, on `(localdb)\MSSQLLocalDB`. To inspect it, connect to that instance in Visual Studio's SQL Server Object Explorer. Do not commit local database files.

## Test accounts

| Name | Email | Profile |
| --- | --- | --- |
| Alex Morgan | alex.morgan@example.test | Public |
| Sam Taylor | sam.taylor@example.test | Public |
| Jordan Lee | jordan.lee@example.test | Private |

Password for all three: `CvSite-TestOnly!42` (fictional local test accounts only).

The seed command creates their CVs, projects, messages and visitor records. Use the project catalogue to find their CVs and test messaging.

## Project structure

- `CVSite.Web` – MVC controllers, views, ViewModels and Identity.
- `CVSite.Business` – services, DTOs and business logic.
- `CVSite.Data` – entities, repositories, DbContext and migrations.

We use .NET 10, EF Core 10.0.16 with the Microsoft.EntityFrameworkCore.Proxies package for lazy loading, SQL Server, Identity and Bootstrap. SkiaSharp 4.159.0 validates uploaded JPEG, PNG and WebP profile pictures. Code and interface text are in English; explanatory code comments are in Swedish.
The comments also have English translations, with English first.

## Project requirements

CVSite includes profiles and CV editing, project memberships and editing, profile search, messaging, account deactivation, visit statistics, XML export and a project API.

**G**
- G1: Homepage with public CVs and the latest project.
- G2–G3: Login and registration.
- G4–G7: Edit profile, password, CV, image and memberships; display CVs according to profile visibility.
- G8–G10: Create, edit and list projects, including visible participants.
- G11: Send messages as an anonymous or registered visitor.
- G12: Search profiles by name.
- G13–G14: Inbox, mark as read and unread-message notifications.

**VG**
- VG1–VG2: Record profile visits and show the count to the owner.
- VG3: Deactivate accounts without deleting them.
- VG4: Delete received messages with confirmation.
- VG5: Find similar profiles.
- VG6: Search by name and skill together.
- VG7: Export your CV, profile image, project memberships and created projects as XML. The export excludes passwords, password hashes and other authentication data.

The application uses Data Annotations, Identity, a relational database, consistent CSS and informative error handling. Final submission must include portable MDF and LDF files.

The Web API returns project summaries as JSON:
- `GET /api/projects` returns the project list.
- `GET /api/projects/latest` returns the latest project or HTTP 404 if there are no projects.

## Working together

Create a feature branch for your task and submit a pull request to main. Coordinate any database changes with the group.

# Svenska

Ett grupprojekt i IK213G (Fullstackutveckling) vid Örebro universitet. Användare kan skapa CV-profiler, dela projekt och skicka meddelanden.

## Starta inlämningen från ZIP-filen

1. Packa upp hela ZIP-filen i en skrivbar lokal mapp och öppna `CVSite.sln` i Visual Studio.
2. Du behöver Windows, Visual Studio 2026 med ASP.NET och webbutveckling, .NET 10 SDK (10.0.203 eller en senare .NET 10 SDK) och SQL Server 2025 Express LocalDB (17.x eller en kompatibel senare version).
3. Låt `CVSite_Submission.mdf` och `CVSite_Submission_log.ldf` ligga tillsammans i `CVSite.Web/App_Data`. Inlämningen öppnar databasen automatiskt. Du kan starta direkt med de medföljande uppgifterna.
4. Välj `CVSite.Web` som startprojekt, välj profilen `https` och tryck på Ctrl+F5. Öppna https://localhost:7169 om webbläsaren inte startar.
5. Använd testkontona nedan. Jämför Jordans privata CV före och efter inloggning och testa sedan projektkatalogen, sökningen, Messages och XML-nedladdningen under My profile.

Kommandona nedan gäller utvecklingskopian. Inlämningens ZIP-fil har redan en egen databas. Hoppa över migrerings- och seedkommandona när du använder den.

## Kom igång med utveckling

Du behöver Windows, Visual Studio 2026 med arbetsbelastningen ASP.NET och webbutveckling, SQL Server Express LocalDB och en stabil .NET 10 SDK (10.0.203 eller en kompatibel senare version av .NET 10 SDK).

Klona repot i GitHub Desktop och öppna `CVSite.sln` i Visual Studio.

Kör följande kommandon i en terminal från repots rotmapp:

```powershell
dotnet restore CVSite.sln
dotnet tool restore
dotnet ef database update --project CVSite.Data --startup-project CVSite.Web
dotnet run --project CVSite.Web --launch-profile https -- --seed-demo-data
```

Det sista kommandot lägger till demodata i den lokala utvecklingsdatabasen. Befintliga uppgifter finns kvar.

Välj `CVSite.Web` som startprojekt, välj HTTPS-profilen och tryck på Ctrl+F5. Du kan också köra:

```powershell
dotnet run --project CVSite.Web --launch-profile https
```

Applikationen körs normalt på https://localhost:7169. Kommandona ovan återställer NuGet-paketen och det lokala EF Core-verktyget (10.0.16). Du behöver inte installera något via npm.

Varje utvecklare har en lokal databas, `CVSite_Development`, på `(localdb)\MSSQLLocalDB`. Anslut till den instansen i SQL Server Object Explorer i Visual Studio för att titta på databasen. Lägg inte de lokala databasfilerna i Git.

## Testkonton

| Namn | E-post | Profil |
| --- | --- | --- |
| Alex Morgan | alex.morgan@example.test | Offentlig |
| Sam Taylor | sam.taylor@example.test | Offentlig |
| Jordan Lee | jordan.lee@example.test | Privat |

Alla tre har lösenordet `CvSite-TestOnly!42` (gäller endast fiktiva lokala testkonton).

Seedkommandot skapar deras CV:n, projekt, meddelanden och besöksposter. Använd projektkatalogen för att hitta deras CV:n och testa meddelanden.

## Projektstruktur

- `CVSite.Web` – MVC-controllers, vyer, ViewModels och Identity.
- `CVSite.Business` – tjänster, DTO:er och affärslogik.
- `CVSite.Data` – entiteter, repositories, DbContext och migrationer.

Vi använder .NET 10, EF Core 10.0.16 med paketet Microsoft.EntityFrameworkCore.Proxies för lazy loading, SQL Server, Identity och Bootstrap. SkiaSharp 4.159.0 validerar uppladdade profilbilder i JPEG, PNG och WebP. Kod och gränssnittstext är på engelska och förklarande kodkommentarer finns på svenska. Kommentarerna finns även på engelska, med den engelska texten först.

## Projektkrav

CVSite har profiler och CV-redigering, projektmedlemskap och projektredigering, profilsökning, meddelanden, kontoavaktivering, besöksstatistik, XML-export och ett projekt-API.

**G**
- G1: Startsida med offentliga CV:n och det senaste projektet.
- G2–G3: Inloggning och registrering.
- G4–G7: Redigera profil, lösenord, CV, bild och medlemskap. Visa CV:n enligt profilens synlighet.
- G8–G10: Skapa, redigera och lista projekt, inklusive synliga deltagare.
- G11: Skicka meddelanden som anonym eller registrerad besökare.
- G12: Sök profiler efter namn.
- G13–G14: Inkorg, markera som läst och aviseringar om olästa meddelanden.

**VG**
- VG1–VG2: Registrera profilbesök och visa antalet för ägaren.
- VG3: Avaktivera konton utan att radera dem.
- VG4: Ta bort mottagna meddelanden med bekräftelse.
- VG5: Hitta liknande profiler.
- VG6: Sök med namn och kompetens samtidigt.
- VG7: Exportera ditt CV, din profilbild, dina projektmedlemskap och de projekt du har skapat som XML. Exporten innehåller inga lösenord, lösenordshashar eller andra autentiseringsuppgifter.

Applikationen använder Data Annotations, Identity, en relationsdatabas, enhetlig CSS och informativ felhantering. Slutinlämningen ska innehålla portabla MDF- och LDF-filer.

Web API:t returnerar projektöversikter i JSON:
- `GET /api/projects` returnerar projektlistan.
- `GET /api/projects/latest` returnerar det senaste projektet eller HTTP 404 om det inte finns några projekt.

## Samarbeta

Skapa en arbetsbranch för din uppgift och öppna en pull request till main. Samordna eventuella databasändringar med gruppen.
