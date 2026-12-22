# CVSite

A group project for IK213G (Full-Stack System Development) at Örebro University. Users can create CV profiles, share projects and send messages.

## Getting started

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

The seed command creates their CVs, projects, messages and visitor records. Use the project catalogue to find their CVs and test messaging. The unfinished homepage and search pages can still be previewed with `?preview=true` in Development.

## Project structure

- `CVSite.Web` – MVC controllers, views, ViewModels and Identity.
- `CVSite.Business` – services, DTOs and business logic.
- `CVSite.Data` – entities, repositories, DbContext and migrations.

We use .NET 10, EF Core 10.0.16 with the Microsoft.EntityFrameworkCore.Proxies package for lazy loading, SQL Server, Identity and Bootstrap. SkiaSharp 4.159.0 validates uploaded JPEG, PNG and WebP profile pictures. Code and interface text are in English; explanatory code comments are in Swedish.

## Project requirements

Login, registration, password change, profile and CV editing, project listing and creation, account deactivation, visit statistics, XML export, messaging and Web API are implemented. G1, G4e, G9, G12, VG5 and VG6 are still under development.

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
- VG7: Export profile information, CV and created projects as XML without passwords or authentication secrets.

The application uses Data Annotations, Identity, a relational database, consistent CSS and informative error handling. Final submission must include portable MDF and LDF files.

The Web API returns project summaries as JSON:
- `GET /api/projects` returns the project list.
- `GET /api/projects/latest` returns the latest project or HTTP 404 if there are no projects.

## Working together

Create a feature branch for your task and submit a pull request to main. Follow the TODO comments in the relevant files and coordinate database changes with the group.
