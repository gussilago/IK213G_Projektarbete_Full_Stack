using System.Data;
using CVSite.Data;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Development;

// Web: The development seeder creates the same made-up data in the existing local database each
// time it is needed. It uses Identity's DbContext and UserManager so accounts and CV data are
// saved together. Program.cs runs it only on an explicit command, outside normal web startup.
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
        // Check the environment, connection and migration history before writing anything.
        // Kontrollera miljö, anslutning och migrationshistorik före varje eventuell skrivning.
        await VerifyDatabaseAsync();

        await SeedDataAsync();
    }

    private async Task SeedDataAsync()
    {
        // Build the made-up records in memory before saving anything.
        // G3, G4, G5: Skapa de fiktiva testposterna i minnet innan någon skrivning görs.
        var data = DevelopmentDemoData.Create();

        // One transaction saves everything together. Serializable makes concurrent runs check
        // the same reserved accounts safely. Without Commit, any changes roll back on error.
        // En transaktion sparar allt tillsammans. Serializable skyddar kontokontrollen vid
        // samtidiga körningar. Utan Commit återställs eventuella ändringar om något går fel.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        int existingAccounts = await CheckReservedAccountsAsync(data.Profiles);
        string message;
        if (existingAccounts == 0)
        {
            await CreateDemoDataAsync(data);
            message = "Created 3 demonstration accounts, 3 profiles, 9 skills, 3 education entries, " +
                "6 experiences, 3 projects, 6 memberships, 6 messages and 9 profile visits.";
        }
        else
        {
            // On a repeat run, check that the full data set exists without saving anything.
            // Vid återkörning krävs en komplett datamängd. Kontrollera uppgifter utan att spara något.
            Require(existingAccounts == data.Profiles.Length, "Reserved account emails or usernames");
            await VerifyRelatedDataAsync(data);
            message = "The complete demonstration dataset already exists. No records were changed.";
        }

        await transaction.CommitAsync();
        Console.WriteLine(message);
    }

    // Check reserved emails and usernames through Identity before creating anything.
    // G2, G3: Kontrollera reserverad e-post och användarnamn via Identity innan något skapas.
    private async Task<int> CheckReservedAccountsAsync(Profile[] profiles)
    {
        int existingAccounts = 0;
        foreach (var profile in profiles)
        {
            string email = profile.ContactEmail!;
            var emailUser = await _userManager.FindByEmailAsync(email);
            var nameUser = await _userManager.FindByNameAsync(email);
            if (emailUser == null && nameUser == null)
            {
                continue;
            }

            // Reject a changed or already used email or username before writing any rows.
            // En ändrad eller upptagen e-post/användarnamn måste avvisas innan några poster skrivs.
            if (emailUser == null || nameUser == null || emailUser.Id != nameUser.Id)
            {
                throw new InvalidOperationException($"Conflicting demo account: {email}. No records were changed.");
            }
            VerifyExistingProfile(profile, emailUser);
            existingAccounts++;
        }
        return existingAccounts;
    }

    private async Task CreateDemoDataAsync(DevelopmentDemoData data)
    {
        // Use Identity to create the accounts first. UserManager checks and hashes the password.
        // This password is only for the three made-up development accounts.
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

        // Track the objects and links we already created. EF adds them in foreign-key order.
        // The same transaction also covers the earlier Identity saves.
        // Lägg till de redan skapade objekten och relationerna i kontextens ändringsspårning.
        // EF ordnar infogning efter främmande nycklar. Samma transaktion omfattar även Identitys tidigare sparoperationer.
        _context.Profiles.AddRange(data.Profiles);
        _context.Projects.AddRange(data.Projects);
        _context.Messages.AddRange(data.Messages);
        _context.ProfileVisits.AddRange(data.Visits);
        await _context.SaveChangesAsync();
    }

    private async Task VerifyDatabaseAsync()
    {
        if (!_environment.IsDevelopment() || !_context.Database.IsSqlServer())
        {
            throw new InvalidOperationException("Demo seeding requires Development and SQL Server LocalDB.");
        }

        // Use SqlClient to read the connection settings. Reject a different instance, database
        // file or login method before the seeder connects.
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

        // The seeder never creates or migrates the database. The developer runs the existing
        // migration first.
        // Seedern skapar eller migrerar aldrig databasen själv. Utvecklaren kör den befintliga migrationen först.
        var applied = await _context.Database.GetAppliedMigrationsAsync();
        var expected = _context.Database.GetMigrations().ToArray();
        if (expected.Length == 0 || !applied.SequenceEqual(expected))
        {
            throw new InvalidOperationException("The development database migration history does not match the application.");
        }
    }

    // Check the existing profile, account and CV without changing the user's data.
    // G2, G3, G4, G5: Verifiera en redan skapad profil, dess konto och CV utan att ändra användarens data.
    private void VerifyExistingProfile(Profile expected, ApplicationUser user)
    {
        string email = expected.ContactEmail!;
        Require(user.Email == email && user.UserName == email && user.IsActive && user.DeactivatedAtUtc == null &&
            user.NormalizedEmail == _userManager.NormalizeEmail(email) &&
            user.NormalizedUserName == _userManager.NormalizeName(email), $"Account {email}");

        // Lazy Loading gets the profile and its lists when we use the links in the same DbContext.
        // Lazy loading hämtar profilen och dess samlingar när vi använder navigationerna inom samma DbContext.
        var actual = user.Profile;
        if (user.PasswordHash == null || actual == null)
        {
            throw new InvalidOperationException($"Incomplete demo account: {email}. No records were changed.");
        }

        // PasswordHasher checks the existing password without saving a change.
        // PasswordHasher kontrollerar det befintliga lösenordet utan att spara någon förändring.
        var passwordResult = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, DemoPassword);
        Require(passwordResult != PasswordVerificationResult.Failed, $"Password {email}");

        Require(actual.FirstName == expected.FirstName && actual.LastName == expected.LastName &&
            actual.Address == expected.Address && actual.ContactEmail == expected.ContactEmail &&
            actual.PhoneNumber == expected.PhoneNumber && actual.IsPrivate == expected.IsPrivate &&
            actual.CreatedAtUtc == expected.CreatedAtUtc, $"Profile {email}");

        // Each expected CV entry must exist once. Extra entries created by users stay.
        // Varje avsedd CV-post ska finnas exakt en gång. Övriga användarposter bevaras.
        // A unique index already stops two skills with the same normalized name on one profile.
        // Ett unikt index hindrar redan två kompetenser med samma normaliserade namn på en profil.
        foreach (var skill in expected.Skills)
        {
            Require(actual.Skills.Any(item => item.Name == skill.Name &&
                item.NormalizedName == skill.NormalizedName), $"Skill {skill.Name}");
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

        // expected is a made-up template in memory. Give it the ID so we can check the links. The
        // repeat run never adds the template to DbContext.
        // expected är bara en fiktiv mall i minnet. Tilldela dess ID för att sedan kunna kontrollera relationerna.
        // Mallen läggs aldrig till i DbContext när seedern körs igen.
        expected.Id = actual.Id;
    }

    // Check that the projects, memberships, messages and visits are complete.
    // G5, G8, G10, G11, G13, G14, VG1, VG2: Verifiera att projekt, medlemskap, meddelanden och besök är kompletta.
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

            // Lazy Loading gets Members. The primary key allows one membership per project and profile.
            // Lazy loading hämtar Members. Primärnyckeln tillåter ett medlemskap per projekt och profil.
            foreach (var member in expected.Members)
            {
                Require(actual.Members.Any(item => item.ProfileId == member.Profile.Id &&
                    item.JoinedAtUtc == member.JoinedAtUtc), $"Membership in {expected.Title}");
            }
        }

        // Check messages in SQL. An anonymous sender has a null profile ID.
        // Meddelanden kontrolleras direkt i SQL. En anonym avsändare har null som profil-ID.
        foreach (var message in data.Messages)
        {
            int? senderId = message.Sender?.Id;
            int matches = await _context.Messages.CountAsync(item => item.RecipientProfileId == message.Recipient.Id &&
                item.SenderProfileId == senderId && item.SenderName == message.SenderName &&
                item.Content == message.Content && item.SentAtUtc == message.SentAtUtc && item.ReadAtUtc == message.ReadAtUtc);
            Require(matches == 1, "Message");
        }

        // The unique index covers the profile and visit key. We check that the expected visit exists.
        // VG1: Det unika indexet gäller profil och besöksnyckel. Vi kontrollerar att besöket finns.
        foreach (var visit in data.Visits)
        {
            bool exists = await _context.ProfileVisits.AnyAsync(item => item.ProfileId == visit.Profile.Id &&
                item.VisitorKey == visit.VisitorKey && item.FirstVisitedAtUtc == visit.FirstVisitedAtUtc);
            Require(exists, "Profile visit");
        }
    }

    // Use the same clear error for a missing or changed demo row. End the transaction without
    // saving.
    // Samma tydliga fel används vid en ofullständig eller ändrad demapost. Transaktionen avslutas utan skrivning.
    private static void Require(bool condition, string description)
    {
        if (!condition)
        {
            throw new InvalidOperationException($"Incomplete or conflicting demo data: {description}. No records were changed.");
        }
    }

}
