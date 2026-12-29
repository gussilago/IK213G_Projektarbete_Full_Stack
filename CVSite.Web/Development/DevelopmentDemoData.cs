using CVSite.Data.Entities;

namespace CVSite.Web.Development;

// Keeps made-up test data in simple entities. The seeder handles database work and checks. This
// file only builds the template in memory.
// G2, G3, G4c, G5, G6, G8, G10, G11, G13, G14, VG1, VG2: Samlar fiktiva testuppgifter i enkla entiteter.
// Seedern sköter databasoperationer och verifiering. Här skapas bara mallen i minnet.
internal class DevelopmentDemoData
{
    public Profile[] Profiles { get; }
    public Project[] Projects { get; }
    public Message[] Messages { get; }
    public List<ProfileVisit> Visits { get; }

    private DevelopmentDemoData(Profile[] profiles, Project[] projects, Message[] messages, List<ProfileVisit> visits)
    {
        Profiles = profiles;
        Projects = projects;
        Messages = messages;
        Visits = visits;
    }

    public static DevelopmentDemoData Create()
    {
        // Build the three made-up profiles in memory. EF gives them IDs when saving.
        // Bygg de tre fiktiva profilerna i minnet. Inga databas-ID:n antas; EF skapar ID:n när poster sparas.

        var alex = CreateProfile("Alex", "Morgan", "alex.morgan@example.test",
            "101 Example Lane, Fictional City", "+1 202 555 0101", false,
            "C#", ".NET", "SQL");
        AddEducation(alex, "Example Institute of Technology", "Bachelor of Software Engineering",
            "Coursework in web development and relational databases.", Date(2022, 8, 22), Date(2025, 6, 13));
        AddExperience(alex, "Example Web Studio", "Web Development Intern",
            "Built Razor layouts and tested form validation.", Date(2024, 6, 3), Date(2024, 8, 16));
        AddExperience(alex, "Fictional Software Lab", "Junior .NET Developer",
            "Maintained C# services and SQL queries.", Date(2025, 8, 11), Date(2026, 6, 12));

        var sam = CreateProfile("Sam", "Taylor", "sam.taylor@example.test",
            "102 Example Lane, Fictional City", "+1 202 555 0102", false,
            "C#", ".NET", "JavaScript");
        AddEducation(sam, "Example College of Computing", "Diploma in Full-Stack Development",
            "Studied client-side interaction and server-side programming.", Date(2023, 8, 21), Date(2025, 6, 13));
        AddExperience(sam, "Fictional Digital Studio", "Frontend Intern",
            "Created responsive Bootstrap interfaces.", Date(2024, 6, 3), Date(2024, 8, 16));
        AddExperience(sam, "Example Applications Lab", "Junior Full-Stack Developer",
            "Developed MVC forms and JavaScript interactions.", Date(2025, 7, 7), Date(2026, 7, 10));

        var jordan = CreateProfile("Jordan", "Lee", "jordan.lee@example.test",
            "103 Example Lane, Fictional City", "+1 202 555 0103", true,
            "SQL", "Python", "HTML");
        AddEducation(jordan, "Fictional Academy of Data Science", "Bachelor of Information Systems",
            "Studied database design, data processing and web fundamentals.", Date(2022, 8, 22), Date(2025, 6, 13));
        AddExperience(jordan, "Example Data Workshop", "Data Intern",
            "Prepared SQL reports and checked sample datasets.", Date(2024, 6, 3), Date(2024, 8, 16));
        AddExperience(jordan, "Fictional Inventory Lab", "Junior Data Analyst",
            "Automated sample inventory reports using Python.", Date(2025, 8, 4), Date(2026, 7, 10));

        // Projects, messages and visits use the same profile objects. EF links the foreign keys
        // when it saves.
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

        return new DevelopmentDemoData(profiles, projects, messages, visits);
    }

    // Creates a profile and its skills in memory. params lets us pass any number of skill names.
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

        // Skills need a display name and a normalized value for searching.
        // Både visningsnamn och normaliserat sökvärde behövs för kompetenserna.
        foreach (var name in skills)
        {
            profile.Skills.Add(new Skill { Name = name, NormalizedName = name.ToUpperInvariant() });
        }

        return profile;
    }

    // Simple shared methods create education and experience entries with all required fields.
    // G4c, G5: Samma enkla hjälpmetoder skapar utbildningar och erfarenheter med alla obligatoriska fält.
    private static void AddEducation(Profile profile, string institution, string qualification,
        string description, DateTime startDate, DateTime endDate)
    {
        profile.Education.Add(new Education
        {
            Institution = institution,
            Qualification = qualification,
            Description = description,
            StartDate = startDate,
            EndDate = endDate
        });
    }

    private static void AddExperience(Profile profile, string employer, string position,
        string description, DateTime startDate, DateTime endDate)
    {
        profile.Experiences.Add(new Experience
        {
            Employer = employer,
            Position = position,
            Description = description,
            StartDate = startDate,
            EndDate = endDate
        });
    }

    // The creator and a second profile join as members. Creating the project and joining it are
    // separate links.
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

    // Create the message with the right sender name. Set a read time only for examples of a read
    // message.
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

    // Make a few unique, repeatable keys for each made-up profile.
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

    // Fixed UTC times let us check the same data on different computers and on repeat runs.
    // Fasta UTC-tider gör att samma dataset kan verifieras på olika datorer och vid återkörning.
    private static DateTime Date(int year, int month, int day)
    {
        return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
    }
}
