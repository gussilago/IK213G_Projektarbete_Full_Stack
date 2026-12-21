using System.Data;
using CVSite.Data;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Development;

// Web/Development: skapar en reproducerbar, fiktiv datamängd i den befintliga lokala utvecklingsdatabasen.
// Klassen använder samma DbContext och UserManager som Identity, så att konton och CV-data sparas tillsammans.
// Kommandot anropas uttryckligen från Program.cs och används aldrig vid vanlig webbstart.
public sealed class DevelopmentDataSeeder
{
    private const string DemoPassword = "CvSite-TestOnly!42";
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public DevelopmentDataSeeder(ApplicationDbContext context,
        UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
    {
        _context = context;
        _userManager = userManager;
        _environment = environment;
    }

    public async Task SeedAsync()
    {
        // Kontrollera miljö, anslutning och migrationshistorik före varje eventuell skrivning.
        await VerifyDatabaseAsync();

        // KRAV G3 G4 G5 – skapa de fiktiva testposterna i minnet innan någon skrivning görs.
        var data = DevelopmentDemoData.Create();

        // Samma transaktion omfattar alla konton och demoposter. Serializable hindrar samtidiga seed-anrop
        // från att skapa samma reserverade konton. Utan Commit återställs sparningarna om ett fel inträffar.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        // KRAV G2 G3 – kontrollera reserverad e-post och användarnamn via Identity innan något skapas.
        int existingAccounts = 0;
        foreach (var profile in data.Profiles)
        {
            var emailUser = await _userManager.FindByEmailAsync(profile.ContactEmail!);
            var nameUser = await _userManager.FindByNameAsync(profile.ContactEmail!);
            if (emailUser == null && nameUser == null)
            {
                continue;
            }

            // En ändrad eller upptagen e-post/användarnamn måste avvisas innan några poster skrivs.
            if (emailUser == null || nameUser == null || emailUser.Id != nameUser.Id)
            {
                throw new InvalidOperationException($"Conflicting demo account: {profile.ContactEmail}. No records were changed.");
            }
            VerifyExistingProfile(profile, emailUser);
            existingAccounts++;
        }

        if (existingAccounts > 0)
        {
            // Vid återkörning krävs en komplett datamängd. Kontrollera uppgifter utan att spara något.
            Require(existingAccounts == data.Profiles.Length, "Reserved account emails or usernames");
            await VerifyRelatedDataAsync(data);
            await transaction.CommitAsync();
            Console.WriteLine("The complete demonstration dataset already exists. No records were changed.");
            return;
        }

        // Skapa först Identity-kontona genom ramverket. UserManager validerar och hashar lösenordet.
        // Vårt lösenord gäller enbart de tre fiktiva Development-kontona.
        foreach (var profile in data.Profiles)
        {
            var user = new ApplicationUser
            {
                UserName = profile.ContactEmail,
                Email = profile.ContactEmail,
                IsActive = true
            };
            var result = await _userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"Could not create {profile.ContactEmail}: " +
                    string.Join("; ", result.Errors.Select(error => error.Description)));
            }

            profile.User = user;
            profile.UserId = user.Id;
        }

        // Lägg till de redan skapade objekten och relationerna i kontextens ändringsspårning.
        // EF ordnar infogning efter främmande nycklar. Commit bekräftar även Identitys tidigare sparoperationer.
        _context.Profiles.AddRange(data.Profiles);
        _context.Projects.AddRange(data.Projects);
        _context.Messages.AddRange(data.Messages);
        _context.ProfileVisits.AddRange(data.Visits);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        Console.WriteLine("Created 3 demonstration accounts, 3 profiles, 9 skills, 3 education entries, " +
            "6 experiences, 3 projects, 6 memberships, 6 messages and 9 profile visits.");
    }

    private async Task VerifyDatabaseAsync()
    {
        if (!_environment.IsDevelopment() || !_context.Database.IsSqlServer())
        {
            throw new InvalidOperationException("Demo seeding requires Development and SQL Server LocalDB.");
        }

        // Läs anslutningssträngens delar med SqlClient. En annan instans, databasfil eller autentisering
        // måste avvisas innan seedern kan ansluta.
        var connection = new SqlConnectionStringBuilder(_context.Database.GetConnectionString());
        var isLocalServer = string.Equals(connection.DataSource, @"(localdb)\MSSQLLocalDB", StringComparison.OrdinalIgnoreCase);
        var isDevelopmentDatabase = string.Equals(connection.InitialCatalog, "CVSite_Development", StringComparison.OrdinalIgnoreCase);
        var hasAlternativeTarget = !string.IsNullOrEmpty(connection.AttachDBFilename) ||
            !string.IsNullOrEmpty(connection.FailoverPartner);
        if (!isLocalServer || !isDevelopmentDatabase || !connection.IntegratedSecurity || hasAlternativeTarget)
        {
            throw new InvalidOperationException("Demo seeding requires (localdb)\\MSSQLLocalDB, CVSite_Development and Windows authentication.");
        }

        if (!await _context.Database.CanConnectAsync())
        {
            throw new InvalidOperationException("The development database is unavailable. Apply the existing migration first.");
        }

        // Seedern skapar eller migrerar aldrig databasen själv. Utvecklaren kör den befintliga migrationen först.
        var applied = await _context.Database.GetAppliedMigrationsAsync();
        var expected = _context.Database.GetMigrations().ToArray();
        if (expected.Length == 0 || !applied.SequenceEqual(expected))
        {
            throw new InvalidOperationException("The development database migration history does not match the application.");
        }
    }

    // KRAV G2 G3 G4 G5 – verifiera en redan skapad profil, dess konto och CV utan att ändra användarens data.
    private void VerifyExistingProfile(Profile expected, ApplicationUser user)
    {
        string email = expected.ContactEmail!;
        Require(user.Email == email && user.UserName == email && user.IsActive && user.DeactivatedAtUtc == null &&
            user.NormalizedEmail == _userManager.NormalizeEmail(email) &&
            user.NormalizedUserName == _userManager.NormalizeName(email), $"Account {email}");

        // Lazy loading hämtar profilen och dess samlingar när vi använder navigationerna inom samma DbContext.
        var actual = user.Profile;
        if (user.PasswordHash == null || actual == null)
        {
            throw new InvalidOperationException($"Incomplete demo account: {email}. No records were changed.");
        }

        // PasswordHasher kontrollerar det befintliga lösenordet utan att spara någon förändring.
        var passwordResult = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, DemoPassword);
        Require(passwordResult != PasswordVerificationResult.Failed, $"Password {email}");

        Require(actual.FirstName == expected.FirstName && actual.LastName == expected.LastName &&
            actual.Address == expected.Address && actual.ContactEmail == expected.ContactEmail &&
            actual.PhoneNumber == expected.PhoneNumber && actual.IsPrivate == expected.IsPrivate &&
            actual.CreatedAtUtc == expected.CreatedAtUtc, $"Profile {email}");

        // Varje avsedd CV-post ska finnas exakt en gång. Övriga användarposter bevaras.
        foreach (var skill in expected.Skills)
        {
            int matches = actual.Skills.Count(item => item.Name == skill.Name && item.NormalizedName == skill.NormalizedName);
            Require(matches == 1, $"Skill {skill.Name}");
        }
        foreach (var education in expected.Education)
        {
            int matches = actual.Education.Count(item => item.Institution == education.Institution &&
                item.Qualification == education.Qualification && item.Description == education.Description &&
                item.StartDate == education.StartDate && item.EndDate == education.EndDate);
            Require(matches == 1, $"Education {education.Qualification}");
        }
        foreach (var experience in expected.Experiences)
        {
            int matches = actual.Experiences.Count(item => item.Employer == experience.Employer &&
                item.Position == experience.Position && item.Description == experience.Description &&
                item.StartDate == experience.StartDate && item.EndDate == experience.EndDate);
            Require(matches == 1, $"Experience {experience.Position}");
        }

        // expected är bara en fiktiv mall i minnet. Tilldela dess ID för att sedan kunna kontrollera relationerna.
        // Mallen läggs aldrig till i DbContext när seedern körs igen.
        expected.Id = actual.Id;
    }

    // KRAV G5 G8 G10 G11 G13 G14 VG1 VG2 – verifiera att projekt, medlemskap, meddelanden och besök är kompletta.
    private async Task VerifyRelatedDataAsync(DevelopmentDemoData data)
    {
        foreach (var expected in data.Projects)
        {
            var matches = await _context.Projects
                .Where(project => project.CreatedByProfileId == expected.CreatedByProfile.Id && project.Title == expected.Title)
                .ToListAsync();
            Require(matches.Count == 1, $"Project {expected.Title}");

            var actual = matches[0];
            Require(actual.Description == expected.Description && actual.CreatedAtUtc == expected.CreatedAtUtc,
                $"Project details {expected.Title}");

            // Lazy loading hämtar projektets deltagare när Members används.
            foreach (var member in expected.Members)
            {
                int count = actual.Members.Count(item => item.ProfileId == member.Profile.Id &&
                    item.JoinedAtUtc == member.JoinedAtUtc);
                Require(count == 1, $"Membership in {expected.Title}");
            }
        }

        // Meddelanden kontrolleras direkt i SQL. En anonym avsändare har null som profil-ID.
        foreach (var message in data.Messages)
        {
            int? senderId = message.Sender?.Id;
            int matches = await _context.Messages.CountAsync(item => item.RecipientProfileId == message.Recipient.Id &&
                item.SenderProfileId == senderId && item.SenderName == message.SenderName &&
                item.Content == message.Content && item.SentAtUtc == message.SentAtUtc && item.ReadAtUtc == message.ReadAtUtc);
            Require(matches == 1, "Message");
        }

        // KRAV VG1 – en avsedd besöksnyckel måste finnas exakt en gång för rätt profil och tidpunkt.
        foreach (var visit in data.Visits)
        {
            int matches = await _context.ProfileVisits.CountAsync(item => item.ProfileId == visit.Profile.Id &&
                item.VisitorKey == visit.VisitorKey && item.FirstVisitedAtUtc == visit.FirstVisitedAtUtc);
            Require(matches == 1, "Profile visit");
        }
    }

    // Samma tydliga fel används vid en ofullständig eller ändrad demapost. Transaktionen avslutas utan skrivning.
    private static void Require(bool condition, string description)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Incomplete or conflicting demo data: {description}. No records were changed.");
        }
    }

}
