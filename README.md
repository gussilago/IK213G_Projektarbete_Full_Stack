# CVSite

## 1. Project overview

CVSite is a three-layer ASP.NET Core MVC project for the IK213G course at Örebro University. It uses .NET 10 and a relational SQL Server database. The current implementation includes authentication, a shared presentation foundation and reproducible demonstration data.

## 2. Course and university

- Course: IK213G – Full-Stack System Development
- University: Örebro University
- Target grade: VG

## 3. Application purpose

The website will let users present their CVs, skills, education, work experience and projects. Visitors will be able to find eligible profiles and contact profile owners. Registered users will manage their own information, projects and inbox subject to authentication, ownership and visibility rules. The VG requirements extend this functionality with visitor statistics, account deactivation, message deletion, similarity searches and XML export.

## 4. Technology stack

- C# and .NET 10, with all three projects targeting `net10.0`.
- ASP.NET Core MVC, Razor views and ASP.NET Core Identity.
- Entity Framework Core 10 and SQL Server Express LocalDB.
- HTML5, CSS, Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0 and jQuery Validation Unobtrusive 4.0.0.
- Frontend libraries are stored locally under `CVSite.Web/wwwroot/lib`. The application uses conventional MVC and Razor. Node.js, npm and a separate JavaScript frontend are unnecessary for this repository.

## 5. Technical prerequisites

| Component | Requirement |
|---|---|
| Operating system | Windows for the established SQL Server Express LocalDB workflow |
| .NET SDK | Compatible stable .NET 10 SDK, as selected by `global.json` |
| Runtimes | .NET 10 runtime and ASP.NET Core 10 runtime |
| Database engine | SQL Server Express LocalDB with the automatic `MSSQLLocalDB` instance |
| Version control | Git, with access to the group's GitHub repository |
| IDE | Visual Studio with .NET 10 support for the documented IDE workflow. Visual Studio 2026 is recommended with the ASP.NET and web development workload. The .NET CLI also supports building and running the solution. |
| Database inspection | SQL Server Data Tools in Visual Studio is useful for SQL Server Object Explorer. The optional `sqlcmd` utility permits command-line SQL inspection. |
| EF Core CLI | Local `dotnet-ef` tool, version 10.0.16, restored from `.config/dotnet-tools.json` |

Install the required components using the [Visual Studio installer](https://visualstudio.microsoft.com/downloads/), [.NET 10 downloads](https://dotnet.microsoft.com/en-us/download/dotnet/10.0), [SQL Server Express LocalDB installation instructions](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb) and [Git for Windows](https://git-scm.com/download/win). When using Visual Studio Installer, select the ASP.NET and web development workload and ensure that SQL Server Express LocalDB is installed. SQL Server Data Tools can be added for database inspection. The SDK includes the runtimes needed for development.

The repository's `global.json` contains:

```json
{
  "sdk": {
    "version": "10.0.203",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

The SDK resolver uses a compatible stable .NET 10 SDK, permitting later feature bands within .NET 10. Run `dotnet --version` from the repository root to verify the SDK actually selected. Keep the projects on .NET 10.

### NuGet packages

These are the direct package references verified in the project files and restored dependencies.

| Project | Package | Version |
|---|---|---|
| CVSite.Data | Microsoft.AspNetCore.Identity.EntityFrameworkCore | 10.0.16 |
| CVSite.Data | Microsoft.EntityFrameworkCore | 10.0.16 |
| CVSite.Data | Microsoft.EntityFrameworkCore.SqlServer | 10.0.16 |
| CVSite.Data | Microsoft.EntityFrameworkCore.Tools | 10.0.16 |
| CVSite.Web | Microsoft.AspNetCore.Identity.UI | 10.0.16 |
| CVSite.Web | Microsoft.EntityFrameworkCore.Design | 10.0.16 |
| CVSite.Business | No direct NuGet package references | Dependencies through project references and applicable transitive packages |

NuGet automatically restores these packages and their transitive dependencies. Individual package installation is unnecessary. The SQL Server provider also restores Microsoft.Data.SqlClient 6.1.8 transitively. Microsoft.EntityFrameworkCore.Proxies is intentionally omitted because queries choose related data through `Include()`, `ThenInclude()` and projections. Lecture 1 demonstrates Include/ThenInclude, while Tutorial Part 2 demonstrates lazy loading. The group's approach makes the selected relationships visible in the query.

## 6. Application architecture

The solution separates presentation, business logic and data access.

| Project | Responsibility | Project references |
|---|---|---|
| CVSite.Web | Controllers, Razor views, ViewModels, forms and HTTP requests, authentication, presentation-level validation and shared visual design | CVSite.Business, CVSite.Data |
| CVSite.Business | Business rules, service interfaces and implementations, ownership and visibility checks, DTO mapping and coordination of database operations | CVSite.Data |
| CVSite.Data | Database entities, EF Core, ApplicationDbContext, relationships, repositories, migrations and Unit of Work | None |

The conventional application flow is:

```text
Razor View
    -> Controller
    -> Business Service
    -> Repository
    -> ApplicationDbContext
    -> SQL Server
```

Web also references Data to configure dependency injection, Identity and the database in `Program.cs`. Normal feature controllers must use Business services for their operations and must never directly manipulate database entities. Identity and the explicit development seeder use the configured shared scoped context for account persistence.

## 7. Project and folder responsibilities

| Path | Purpose |
|---|---|
| `CVSite.sln` | Visual Studio solution at the repository root |
| `CVSite.Web/Controllers`, `Views`, `ViewModels` | MVC endpoints, Razor pages and presentation input/output models |
| `CVSite.Web/Areas/Identity`, `Authentication` | Identity page customisations and active-account authentication checks |
| `CVSite.Web/ViewComponents`, `wwwroot` | Shared components, styling, images and local frontend libraries |
| `CVSite.Web/Development`, `Program.cs` | Explicit local demonstration-data command and application composition |
| `CVSite.Business/Interfaces`, `Services`, `DTOs` | Service contracts, implementations and data transfer models |
| `CVSite.Data/Entities`, `Configurations` | Ten application entities and their relational model configuration |
| `CVSite.Data/Interfaces`, `Repositories`, `Queries` | Data access contracts, implementations and reusable queries |
| `CVSite.Data/ApplicationDbContext.cs`, `Migrations` | Identity and application persistence, Unit of Work implementation and database schema history |

## 8. Installation and first start

Complete the following steps on each developer's Windows PC.

1. Install the prerequisites above.
2. Clone the repository using the following PowerShell commands from your chosen parent directory.

   ```powershell
   git clone --branch main https://github.com/gussilago/IK213G_Projektarbete_Full_Stack.git
   Set-Location IK213G_Projektarbete_Full_Stack
   ```

3. Open `CVSite.sln` in Visual Studio. Run every remaining command from the repository root, where `CVSite.sln` and `global.json` are located.
4. Verify the SDK, runtimes and LocalDB instance.

   ```powershell
   dotnet --list-sdks
   dotnet --version
   dotnet --list-runtimes
   sqllocaldb info MSSQLLocalDB
   ```

   Confirm a compatible stable .NET 10 SDK, Microsoft.NETCore.App 10.0.x and Microsoft.AspNetCore.App 10.0.x. If the LocalDB instance is stopped, `sqllocaldb start MSSQLLocalDB` starts it. If the command is missing, verify LocalDB installation before continuing.

5. Restore the NuGet dependencies and local EF Core tool.

   ```powershell
   dotnet restore CVSite.sln
   dotnet tool restore
   dotnet ef --version
   dotnet build CVSite.sln
   ```

6. Apply the existing migrations. For an existing database with the configured name, verify that it belongs to CVSite before applying migrations.

   ```powershell
   $env:ASPNETCORE_ENVIRONMENT = "Development"
   dotnet ef database update --project CVSite.Data --startup-project CVSite.Web
   ```

   EF Core creates the local database and applies the existing migrations if it does not exist.

7. Create the demonstration records.

   ```powershell
   dotnet run --project CVSite.Web --launch-profile https -- --seed-demo-data
   ```

8. Select CVSite.Web as the startup project in Visual Studio and select the `https` launch profile.
9. Start the website using Visual Studio or the command in section 12. Open the HTTPS address shown in the terminal.
10. Select **Log in** and use one of the accounts in section 11.

## 9. Database configuration and inspection

The configured `DefaultConnection` in `CVSite.Web/appsettings.json` is:

```text
Server=(localdb)\MSSQLLocalDB;Database=CVSite_Development;Trusted_Connection=True;MultipleActiveResultSets=false;TrustServerCertificate=True
```

- Server instance: `(localdb)\MSSQLLocalDB`
- Database: `CVSite_Development`
- Authentication: integrated Windows authentication
- Initial migration: `20261220100821_InitialCreate`
- Incremental migration: `20261220174129_IncreaseMessageSenderNameLength` (widens the persisted message sender name from 100 to 201 characters)

Each developer has an independent local database. Migrations recreate the schema and the seeder recreates the demonstration data. Local development databases are independent of Git. The connection uses no hardcoded machine-specific database paths. Keep development MDF/LDF database files out of the repository.

To inspect the database in Visual Studio:

1. Select **View**.
2. Open **SQL Server Object Explorer**.
3. Choose **Add SQL Server** or connect to a server.
4. Enter `(localdb)\MSSQLLocalDB`.
5. Use Windows Authentication and connect.
6. Expand **Databases**.
7. Locate **CVSite_Development**.
8. Expand **Tables** to view the database tables.

The database can exist even before SQL Server Object Explorer has established a connection to the instance. To list the applied migrations, run the following command from the repository root:

```powershell
dotnet ef migrations list --project CVSite.Data --startup-project CVSite.Web
```

For the teacher's final submission, the completed application must include portable MDF and LDF files and an appropriate application-directory-based connection string. When preparing that submission, stop the application, detach the finalized LocalDB database and copy the actual MDF/LDF pair together into `CVSite.Web/App_Data`. Create the directory if needed. Test the packaged database on another Windows PC. Final database packaging is a separate submission task.

## 10. Demonstration-data setup

After the existing migrations are applied, execute this verified command from the repository root:

```powershell
dotnet run --project CVSite.Web --launch-profile https -- --seed-demo-data
```

The command runs explicitly in Development, verifies the intended LocalDB instance, database name, Windows authentication and migration history, writes a complete dataset within a transaction, and exits. Starting the website normally does not seed data. The command refuses Production and a different database target.

The three fictional accounts have independent CV data and shared skills. The seeder creates 3 profiles, 9 skills, 3 education entries, 6 experiences, 3 projects, 6 memberships, 6 messages and 9 synthetic visitor records. No profile image is stored, so the existing fallback applies. Accounts are created through ASP.NET Core Identity with normal password validation and hashing.

| Project | Creator | Members | Created |
|---|---|---|---|
| Student Portfolio System | Alex | Alex, Sam | 2026-09-10 |
| Task Management Application | Sam | Sam, Jordan | 2026-09-25 |
| Inventory Management System | Jordan | Jordan, Alex | 2026-10-12 |

Every account receives two messages, one read and one unread. Sam receives an anonymous message. Alex, Sam and Jordan have three, two and four unique synthetic visitors respectively. Inventory Management System is the latest demonstration project.

A repeat with the complete matching dataset succeeds without inserting records. If reserved accounts conflict or demonstration records are missing or altered, the command stops and reports the problem. Any unrelated user-created data is preserved. Keep local demonstration data as needed during development. Changes made to the original demonstration records may cause later seed attempts to report a conflict.

## 11. Demonstration accounts

The following password is intentionally public and is for fictional local Development accounts only.

| Name | Email | Development-only password | Profile visibility | Skills | Account status |
|---|---|---|---|---|---|
| Alex Morgan | alex.morgan@example.test | CvSite-TestOnly!42 | Public | C#, .NET, SQL | Active |
| Sam Taylor | sam.taylor@example.test | CvSite-TestOnly!42 | Public | C#, .NET, JavaScript | Active |
| Jordan Lee | jordan.lee@example.test | CvSite-TestOnly!42 | Private | SQL, Python, HTML | Active |

All three logins have been verified through the normal Identity login flow. Do not use these credentials in Production. The accounts support authenticated development and future tests of public/private profiles, shared skills, project ownership and membership, messages and visitor statistics.

The records are persistent database data after seeding. The separate Development presentation previews use temporary synthetic examples. Unfinished application features may display preview data or empty models until they are connected to their Business services.

## 12. Running the application

From the repository root:

```powershell
dotnet run --project CVSite.Web --launch-profile https
```

The verified launch profile specifies `https://localhost:7169` and `http://localhost:5062` and sets `ASPNETCORE_ENVIRONMENT` to `Development`. Open the HTTPS address. If your local HTTPS development certificate requires trust, run `dotnet dev-certs https --trust` and follow the Windows prompt. In Visual Studio, set CVSite.Web (`CVSite.Web.csproj`) as the startup project and choose `https`, then use Start or Ctrl+F5.

Log in with a demonstration account. Alternatively, the existing registration flow creates a new Identity account and a private profile in one transaction. Local registration and login do not require confirmed email. Standard password change is available in Identity account management.

## 13. Current implementation status

- Implemented and verified: registration, login, logout, standard password change, demonstration-account login and the shared Identity authentication foundation. Active-account checks reject inactive users and their cookies, and permanent Identity account deletion is blocked.
- Implemented presentation: all 18 prepared page layouts, common navigation, form models, validation, shared design and the Development-only preview system. Unfinished change forms have disabled save controls.
- Prepared contracts and structure: business service interfaces and DTOs, repository interfaces and implementations, query helpers, database entities and relationships, migration, Unit of Work and Web API structure.
- Persistent test data: the explicit seeder creates actual Identity and CV records in the local database.
- Pending functionality: profile and CV operations, image upload/storage, project operations and memberships, search, similarity matching, messaging and notifications, visitor tracking/statistics, account deactivation, XML export and Web API operations. Database packaging remains a final submission task.

## 14. Examination requirements (G and VG)

The status table reflects the current functionality. Prepared layouts, contracts and seeded records represent partial progress on the associated requirements.

### General requirements

| Requirement | Current status |
|---|---|
| ASP.NET Core MVC | Foundation implemented |
| Consistent CSS-based presentation | Shared design and layouts implemented |
| SQL Server relational database | Schema and development database verified |
| Appropriate layered architecture | Three-layer foundation implemented |
| Web application structure | MVC solution and layouts implemented |
| Data Annotations | Form and entity validation foundation implemented |
| Informative exception handling | Shared error handling foundation implemented; feature-specific handling remains |
| ASP.NET Core Identity | Core authentication verified |
| Consistent and understandable code | Shared conventions established; continue throughout implementation |
| Portable MDF and LDF database files | Pending final submission |

### G requirements

| ID | Requirement | Current status |
|---|---|---|
| G1 | Homepage displaying selected public CVs and the latest created project | Layout and contract prepared; database-backed selection pending |
| G2 | User login | Implemented and verified |
| G3 | User registration | Implemented and verified |
| G4 | User editing: password, profile information and visibility, skills, education, experience, profile picture and project memberships | Password change verified; remaining operations pending |
| G5 | Individual CV page with contact information, skills, education, experience, picture and projects | Layout and contract prepared; retrieval and checks pending |
| G6 | Public and private profile visibility | Query and model foundation implemented; complete visibility behaviour pending |
| G7 | Authorized access to CVs and associated projects | Foundation established; complete authorization pending |
| G8 | Project creation | Layout and contract prepared; pending |
| G9 | Editing projects created by the authenticated user | Layout and contract prepared; ownership enforcement and editing pending |
| G10 | Project directory and participant information with appropriate visibility restrictions | Layout and contract prepared; retrieval and restrictions pending |
| G11 | Messaging between visitors and profile owners, including anonymous and authenticated senders | Layout and contract prepared; sending pending |
| G12 | Name-based profile search with appropriate visibility | Layout and contract prepared; query and visibility pending |
| G13 | Received messages and marking messages as read | Layout and contract prepared; inbox operations pending |
| G14 | Global notification of unread messages | Component prepared; actual unread count pending |

### VG requirements

| ID | Requirement | Current status |
|---|---|---|
| VG1 | Record unique profile visitors | Entity and contract prepared; visitor recording pending |
| VG2 | Display visitor statistics to the profile owner | Layout and contract prepared; owner-only statistics pending |
| VG3 | Account deactivation without permanent deletion; deactivated users excluded from relevant views and searches | Active-account checks and deletion protection implemented; deactivation and complete exclusion pending |
| VG4 | Authorized deletion of received messages with a confirmation mechanism other than `window.confirm()` | Confirmation view and contract prepared; authorized deletion pending |
| VG5 | Find similar profiles based on profile information | Layout and contract prepared; matching pending |
| VG6 | Combined name and skill search | Layout and contract prepared; combined search pending |
| VG7 | XML serialization of profile information, CV and applicable projects without authentication secrets | Export DTO and prepared control; retrieval and XML serialization pending |

Additional syllabus coverage includes the prepared Web API structure for data exchange between web applications. API functionality remains pending.

## 15. Development workflow

Start with a requirement in section 14 and follow its Swedish TODO comments in the relevant controller, Business service and Data repository. The source files describe the expected validation, ownership checks and persistence operations.

The Development-only layout previews are available by adding `?preview=true` to prepared routes such as `/`, `/Projects`, `/Profile/Details/1` and `/Search`. Sign in with a demonstration account to view protected routes such as `/Profile/Mine`, `/Profile/Edit` and `/Messages/Inbox`. The previews use separate fictional examples until the Business services are connected.

If the database model changes during development, coordinate the change with the group and create a new migration from the repository root:

```powershell
dotnet ef migrations add DescriptiveName --project CVSite.Data --startup-project CVSite.Web --output-dir Migrations
dotnet ef database update --project CVSite.Data --startup-project CVSite.Web
```

## 16. Basic development conventions

- Follow `.editorconfig`, the existing naming conventions and the established three application layers. Technical identifiers and interface text are in English.
- Use injected Business service interfaces in feature controllers, DTOs between layers and ViewModels for presentation. Keep database operations in Data.
- Use the existing shared scoped DbContext and Unit of Work. Coordinate membership changes through IProjectService.
- Retrieve authenticated user identity from the server. Validate ownership, visibility and input in the appropriate layer, using Data Annotations, server-side ModelState checks and antiforgery protection for form submissions.
- Reuse the shared Bootstrap design, Razor layouts and local libraries. Keep explanatory source-code comments in Swedish.
- Use Windows CRLF line endings and UTF-8 for application source and configuration. Follow `.editorconfig` and `.gitattributes`, and preserve the original third-party libraries.
- Coordinate model changes and migrations with the group. Preserve previously applied migration history and keep local database files, secrets, internal documentation and build outputs outside version control.
- Use the reproducible demonstration dataset to exercise future functionality when implemented. Update the requirement status in this README as functionality is verified.
