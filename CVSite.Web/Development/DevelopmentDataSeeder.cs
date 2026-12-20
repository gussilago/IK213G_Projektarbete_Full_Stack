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

        // Bygg de tre fiktiva profilerna i minnet. Inga databas-ID:n antas; EF skapar ID:n när poster sparas.

        var alex = CreateProfile("Alex", "Morgan", "alex.morgan@example.test",
            "101 Example Lane, Fictional City", "+1 202 555 0101", false,
            "C#", ".NET", "SQL");
        alex.Education.Add(new Education
        {
            Institution = "Example Institute of Technology",
            Qualification = "Bachelor of Software Engineering",
            Description = "Coursework in web development and relational databases.",
            StartDate = Date(2022, 8, 22), EndDate = Date(2025, 6, 13)
        });
        alex.Experiences.Add(new Experience
        {
            Employer = "Example Web Studio", Position = "Web Development Intern",
            Description = "Built Razor layouts and tested form validation.",
            StartDate = Date(2024, 6, 3), EndDate = Date(2024, 8, 16)
        });
        alex.Experiences.Add(new Experience
        {
            Employer = "Fictional Software Lab", Position = "Junior .NET Developer",
            Description = "Maintained C# services and SQL queries.",
            StartDate = Date(2025, 8, 11), EndDate = Date(2026, 6, 12)
        });

        var sam = CreateProfile("Sam", "Taylor", "sam.taylor@example.test",
            "102 Example Lane, Fictional City", "+1 202 555 0102", false,
            "C#", ".NET", "JavaScript");
        sam.Education.Add(new Education
        {
            Institution = "Example College of Computing",
            Qualification = "Diploma in Full-Stack Development",
            Description = "Studied client-side interaction and server-side programming.",
            StartDate = Date(2023, 8, 21), EndDate = Date(2025, 6, 13)
        });
        sam.Experiences.Add(new Experience
        {
            Employer = "Fictional Digital Studio", Position = "Frontend Intern",
            Description = "Created responsive Bootstrap interfaces.",
            StartDate = Date(2024, 6, 3), EndDate = Date(2024, 8, 16)
        });
        sam.Experiences.Add(new Experience
        {
            Employer = "Example Applications Lab", Position = "Junior Full-Stack Developer",
            Description = "Developed MVC forms and JavaScript interactions.",
            StartDate = Date(2025, 7, 7), EndDate = Date(2026, 7, 10)
        });

        var jordan = CreateProfile("Jordan", "Lee", "jordan.lee@example.test",
            "103 Example Lane, Fictional City", "+1 202 555 0103", true,
            "SQL", "Python", "HTML");
        jordan.Education.Add(new Education
        {
            Institution = "Fictional Academy of Data Science",
            Qualification = "Bachelor of Information Systems",
            Description = "Studied database design, data processing and web fundamentals.",
            StartDate = Date(2022, 8, 22), EndDate = Date(2025, 6, 13)
        });
        jordan.Experiences.Add(new Experience
        {
            Employer = "Example Data Workshop", Position = "Data Intern",
            Description = "Prepared SQL reports and checked sample datasets.",
            StartDate = Date(2024, 6, 3), EndDate = Date(2024, 8, 16)
        });
        jordan.Experiences.Add(new Experience
        {
            Employer = "Fictional Inventory Lab", Position = "Junior Data Analyst",
            Description = "Automated sample inventory reports using Python.",
            StartDate = Date(2025, 8, 4), EndDate = Date(2026, 7, 10)
        });

        // Samma profilobjekt används i projekt, meddelanden och besök. EF kopplar främmande nycklar vid sparande.
        Profile[] profiles = { alex, sam, jordan };
        Project[] projects =
        {
            CreateProject("Student Portfolio System",
                "A web application for students to showcase CVs, skills and collaborative projects.",
                Date(2026, 9, 10), alex, sam),
            CreateProject("Task Management Application",
                "A collaborative tool for organising tasks, priorities and team deadlines.",
                Date(2026, 9, 25), sam, jordan),
            CreateProject("Inventory Management System",
                "A system for monitoring stock levels and generating inventory reports.",
                Date(2026, 10, 12), jordan, alex)
        };
        Message[] messages =
        {
            CreateMessage(alex, sam, "Could you review the portfolio project layout?", Date(2026, 10, 15), false),
            CreateMessage(alex, jordan, "I have prepared the sample database queries.", Date(2026, 10, 16), true),
            CreateMessage(sam, alex, "Let's discuss the task management milestones.", Date(2026, 10, 17), true),
            CreateMessage(sam, null, "I would like to know more about your web development experience.", Date(2026, 10, 18), false),
            CreateMessage(jordan, sam, "Can we review the inventory report together?", Date(2026, 10, 19), false),
            CreateMessage(jordan, alex, "The inventory prototype looks ready for review.", Date(2026, 10, 20), true)
        };
        var visits = new List<ProfileVisit>();
        visits.AddRange(CreateVisits(alex, 3));
        visits.AddRange(CreateVisits(sam, 2));
        visits.AddRange(CreateVisits(jordan, 4));

        // Identitetslagret använder samma scoped DbContext. Hela datamängden måste sparas atomärt.
        // Serializable hindrar ett samtidigt seedkommando från att skapa samma reserverade konton.
        // Om någon användare eller relation inte kan skapas rullas de tidigare skrivningarna tillbaka innan commit.
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        // Identity normaliserar e-post och användarnamn. Kontrollera båda, eftersom ett manuellt konto
        // kan använda en reserverad adress eller ett reserverat användarnamn.
        var normalizedEmails = profiles.Select(p => _userManager.NormalizeEmail(p.ContactEmail!)).ToArray();
        var normalizedNames = profiles.Select(p => _userManager.NormalizeName(p.ContactEmail!)).ToArray();
        // Hämta endast de reserverade kontona och deras CV-listor. Include/ThenInclude väljer relationerna;
        // AsSplitQuery undviker att flera samlingar blir en stor kombination i samma SQL-resultat.
        var existingUsers = await _context.Users
            .Where(u => normalizedEmails.Contains(u.NormalizedEmail) || normalizedNames.Contains(u.NormalizedUserName))
            .Include(u => u.Profile)!.ThenInclude(p => p!.Skills)
            .Include(u => u.Profile)!.ThenInclude(p => p!.Education)
            .Include(u => u.Profile)!.ThenInclude(p => p!.Experiences)
            .AsSplitQuery().ToListAsync();

        if (existingUsers.Count != 0)
        {
            // En fullständig återkörning verifierar befintliga värden och skriver ingenting.
            // En ofullständig eller ändrad datamängd avbryter i stället för att skriva över användardata.
            Require(existingUsers.Count == profiles.Length, "Reserved account emails or usernames");
            await VerifyExistingAsync(profiles, projects, messages, visits, existingUsers);
            await transaction.CommitAsync();
            Console.WriteLine("The complete demonstration dataset already exists. No records were changed.");
            return;
        }

        // Skapa först Identity-kontona genom ramverket. UserManager validerar och hashar lösenordet.
        // Vårt lösenord gäller enbart de tre fiktiva Development-kontona.
        foreach (var profile in profiles)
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
        _context.Profiles.AddRange(profiles);
        _context.Projects.AddRange(projects);
        _context.Messages.AddRange(messages);
        _context.ProfileVisits.AddRange(visits);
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

    // Kontrollera alla avsedda demoposter utan skrivning. Dictionary kopplar de fiktiva profilobjekten
    // till deras riktiga ID:n i den här databasen. Olika utvecklare kan ha olika ID:n.
    private async Task VerifyExistingAsync(Profile[] profiles, Project[] projects, Message[] messages,
        List<ProfileVisit> visits, List<ApplicationUser> users)
    {
        var actualProfileIds = new Dictionary<Profile, int>();
        foreach (var expected in profiles)
        {
            var matchingUsers = users.Where(user => user.Email == expected.ContactEmail
                && user.UserName == expected.ContactEmail).ToList();
            Require(matchingUsers.Count == 1, $"Account {expected.ContactEmail}");
            var user = matchingUsers[0];
            var normalizedEmail = _userManager.NormalizeEmail(expected.ContactEmail!);
            var normalizedName = _userManager.NormalizeName(expected.ContactEmail!);

            Require(user.IsActive && user.DeactivatedAtUtc is null
                && user.NormalizedEmail == normalizedEmail && user.NormalizedUserName == normalizedName,
                $"Account {expected.ContactEmail}");

            if (user.PasswordHash is null || user.Profile is null)
            {
                throw new InvalidOperationException($"Incomplete demo account: {expected.ContactEmail}. No records were changed.");
            }

            // PasswordHasher verifierar den befintliga hashen via Identity utan att uppdatera kontot.
            var passwordResult = _userManager.PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, DemoPassword);
            Require(passwordResult != PasswordVerificationResult.Failed, $"Password {expected.ContactEmail}");

            var actual = user.Profile;
            var namesMatch = actual.FirstName == expected.FirstName && actual.LastName == expected.LastName;
            var contactMatches = actual.Address == expected.Address && actual.ContactEmail == expected.ContactEmail
                && actual.PhoneNumber == expected.PhoneNumber;
            var profileMatches = actual.IsPrivate == expected.IsPrivate && actual.CreatedAtUtc == expected.CreatedAtUtc;
            Require(namesMatch && contactMatches && profileMatches, $"Profile {expected.ContactEmail}");

            // Varje avsedd post måste finnas exakt en gång. Ytterligare användardata bevaras.
            // Samlingarna är redan laddade genom Include/ThenInclude; Count används här på respektive profil.
            foreach (var skill in expected.Skills)
            {
                var matchingSkills = actual.Skills.Count(item => item.Name == skill.Name
                    && item.NormalizedName == skill.NormalizedName);
                Require(matchingSkills == 1, $"Skill {skill.Name}");
            }

            foreach (var education in expected.Education)
            {
                var matchingEducation = actual.Education.Count(item => item.Institution == education.Institution
                    && item.Qualification == education.Qualification && item.Description == education.Description
                    && item.StartDate == education.StartDate && item.EndDate == education.EndDate);
                Require(matchingEducation == 1, $"Education {education.Qualification}");
            }

            foreach (var experience in expected.Experiences)
            {
                var matchingExperiences = actual.Experiences.Count(item => item.Employer == experience.Employer
                    && item.Position == experience.Position && item.Description == experience.Description
                    && item.StartDate == experience.StartDate && item.EndDate == experience.EndDate);
                Require(matchingExperiences == 1, $"Experience {experience.Position}");
            }

            actualProfileIds.Add(expected, actual.Id);
        }

        // Projekten identifieras med titel och den riktiga skaparprofilens ID.
        foreach (var expected in projects)
        {
            var creatorId = actualProfileIds[expected.CreatedByProfile];
            var matches = await _context.Projects.Include(project => project.Members)
                .Where(project => project.CreatedByProfileId == creatorId && project.Title == expected.Title)
                .ToListAsync();
            Require(matches.Count == 1, $"Project {expected.Title}");

            var actual = matches[0];
            Require(actual.Description == expected.Description && actual.CreatedAtUtc == expected.CreatedAtUtc,
                $"Project details {expected.Title}");
            foreach (var member in expected.Members)
            {
                var profileId = actualProfileIds[member.Profile];
                var matchingMemberships = actual.Members.Count(item => item.ProfileId == profileId
                    && item.JoinedAtUtc == member.JoinedAtUtc);
                Require(matchingMemberships == 1, $"Membership in {expected.Title}");
            }
        }

        // Kontrollera meddelanden direkt i SQL. En anonym avsändare har null som profil-ID.
        foreach (var message in messages)
        {
            var recipientId = actualProfileIds[message.Recipient];
            int? senderId = null;
            if (message.Sender != null)
            {
                senderId = actualProfileIds[message.Sender];
            }

            var matchingMessages = await _context.Messages.CountAsync(item => item.RecipientProfileId == recipientId
                && item.SenderProfileId == senderId && item.SenderName == message.SenderName
                && item.Content == message.Content && item.SentAtUtc == message.SentAtUtc
                && item.ReadAtUtc == message.ReadAtUtc);
            Require(matchingMessages == 1, "Message");
        }

        // Varje avsedd unik besöksnyckel måste finnas för rätt profil och tidpunkt.
        foreach (var visit in visits)
        {
            var profileId = actualProfileIds[visit.Profile];
            var matchingVisits = await _context.ProfileVisits.CountAsync(item => item.ProfileId == profileId
                && item.VisitorKey == visit.VisitorKey && item.FirstVisitedAtUtc == visit.FirstVisitedAtUtc);
            Require(matchingVisits == 1, "Profile visit");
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

    // Skapar en profil och dess kompetenser i minnet. Parametern params tillåter ett valfritt antal kompetensnamn.
    private static Profile CreateProfile(string firstName, string lastName, string email,
        string address, string phone, bool isPrivate, params string[] skills)
    {
        var profile = new Profile
        {
            FirstName = firstName,
            LastName = lastName,
            ContactEmail = email,
            Address = address,
            PhoneNumber = phone,
            IsPrivate = isPrivate,
            CreatedAtUtc = Date(2026, 8, 20)
        };

        // Både visningsnamn och normaliserat sökvärde behövs för kompetenserna.
        foreach (var name in skills)
        {
            profile.Skills.Add(new Skill { Name = name, NormalizedName = name.ToUpperInvariant() });
        }

        return profile;
    }

    // Skaparen och en annan profil blir medlemmar. Skaparskapet är en separat relation från deltagandet.
    private static Project CreateProject(string title, string description, DateTime createdAt, Profile creator, Profile participant)
    {
        var project = new Project
        {
            Title = title,
            Description = description,
            CreatedAtUtc = createdAt,
            CreatedByProfile = creator
        };
        project.Members.Add(new ProjectMembership
        {
            Project = project,
            Profile = creator,
            JoinedAtUtc = createdAt
        });
        project.Members.Add(new ProjectMembership
        {
            Project = project,
            Profile = participant,
            JoinedAtUtc = createdAt.AddDays(1)
        });
        return project;
    }

    // Bygg meddelandet med rätt avsändarnamn och ett läsdatum endast om exemplet ska illustrera ett läst meddelande.
    private static Message CreateMessage(Profile recipient, Profile? sender, string content, DateTime sentAt, bool isRead)
    {
        var senderName = "Example Visitor";
        if (sender != null)
        {
            senderName = $"{sender.FirstName} {sender.LastName}";
        }

        DateTime? readAt = null;
        if (isRead)
        {
            readAt = sentAt.AddHours(2);
        }

        return new Message
        {
            Recipient = recipient,
            Sender = sender,
            SenderName = senderName,
            Content = content,
            SentAtUtc = sentAt,
            ReadAtUtc = readAt
        };
    }

    // Generera ett litet antal unika, reproducerbara nycklar för varje fiktiv profil.
    private static List<ProfileVisit> CreateVisits(Profile profile, int count)
    {
        var visits = new List<ProfileVisit>();
        for (var index = 1; index <= count; index++)
        {
            visits.Add(new ProfileVisit
            {
                Profile = profile,
                VisitorKey = $"demo-{profile.FirstName.ToLowerInvariant()}-{index}",
                FirstVisitedAtUtc = Date(2026, 11, index).AddHours(index)
            });
        }

        return visits;
    }

    // Fasta UTC-tider gör att samma dataset kan verifieras på olika datorer och vid återkörning.
    private static DateTime Date(int year, int month, int day)
    {
        return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
    }
}
