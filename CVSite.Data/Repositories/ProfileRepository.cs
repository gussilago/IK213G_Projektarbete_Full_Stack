using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Queries;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: Holds database queries for profiles, CVs and pictures.
// Methods/Teknik: EF Core, LINQ and Repository Pattern. We filter in SQL and load parts of the CV
// when Business needs them.
// Data: Här finns databasfrågorna för profiler, CV och bilder.
// Teknik: EF Core, LINQ och Repository Pattern. Vi filtrerar i SQL och laddar CV-delarna när Business behöver dem.
// G1, G4b, G4c, G4d, G5, G6, G7, G12, VG3, VG5, VG6: Profiluppslag, synlighet och sökning.
public class ProfileRepository : RepositoryBase<Profile>, IProfileRepository
{
    public ProfileRepository(ApplicationDbContext context) : base(context)
    {
    }

    // Finds an active owner by Identity ID and checks their status in SQL.
    // G4b, G4c, G4d, VG3: Uppslag av en aktiv ägare via Identity-ID, med aktivitetskontrollen i SQL.
    public Task<Profile?> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        // EF turns User.IsActive into SQL without loading User. Get only an active profile for the
        // user ID from the server.
        // EF översätter User.IsActive till SQL utan att User-navigationen behöver laddas.
        // Hämta endast en aktiv profil för den serveridentifierade användaren.
        return Context.Profiles.SingleOrDefaultAsync(profile => profile.UserId == userId && profile.User.IsActive, cancellationToken);
    }

    // The home page selection always uses active, public profiles. Take limits the number of rows
    // in SQL before ToListAsync.
    // G1, G6, VG3: Startsidans urval består alltid av aktiva, offentliga profiler. Take begränsar antalet i SQL innan ToListAsync.
    public async Task<IReadOnlyList<Profile>> GetPublicAsync(int count, CancellationToken cancellationToken = default)
    {
        // The home page always uses active public profiles, even for signed-in visitors.
        // Startsidan använder alltid aktiva och offentliga profiler, även för inloggade.
        return await Context.Profiles.PublicProfiles()
            .AsNoTracking()
            .OrderByDescending(profile => profile.CreatedAtUtc)
            .ThenByDescending(profile => profile.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    // Combines the profile ID with the shared filter before giving basic details to Business.
    // G6, G7, VG1, VG3: En profils ID kombineras med det gemensamma filtret innan grunduppgifterna lämnas till Business.
    public Task<Profile?> GetVisibleByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        return Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    public Task<Profile?> GetVisibleWithSkillsByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // Gets the starting profile and its skills from the set of profiles the visitor can see.
        // VG5, G6, G7, VG3: Hämta utgångsprofilen och dess kompetenser inom besökarens synliga urval.
        return Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .Include(profile => profile.Skills)
            .FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Profile>> GetVisibleWithSkillsAsync(int excludedProfileId, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // The comparison needs every candidate's skills. Include saves us from making a query for
        // each profile.
        // VG5: Vi använder Include eftersom jämförelsen behöver alla kandidaters kompetenser. Då slipper vi en fråga per profil.
        return await Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .Where(profile => profile.Id != excludedProfileId)
            .Include(profile => profile.Skills)
            .ToListAsync(cancellationToken);
    }

    // Gets a visible profile whose CV links can be loaded when Business uses them.
    // G4c, G5, G7: Hämta en synlig profil vars CV-relationer kan laddas när Business använder dem.
    public Task<Profile?> GetWithCvAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // Methods/Teknik: Lazy Loading gets Skills, Education, Experiences and ProjectMemberships
        // after the profile, when used. The context tracks the entity during the request. We get
        // picture bytes separately and only when needed.
        // TEKNIK lazy loading – hämta profilen först och låt EF hämta Skills, Education, Experiences och ProjectMemberships vid åtkomst.
        // Kontexten spårar entiteten under begäran. Bildbytes hämtas separat och endast vid behov.
        return Context.Profiles.VisibleTo(isAuthenticated)
            .SingleOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    // AnyAsync checks in SQL if a picture exists without loading the large byte array.
    // G4d, G5: AnyAsync testar bildförekomst i SQL utan att hämta den stora byte-arrayen.
    public Task<bool> HasImageAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileImages.AnyAsync(image => image.ProfileId == profileId, cancellationToken);
    }

    // Gets the picture bytes or tracked picture after Business checks ownership or visibility.
    // G4d, G5, G6, G7: Hämta bildens bytes eller spårade bildrad efter Business ägar- eller synlighetskontroll.
    public Task<ProfileImage?> GetImageAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileImages.SingleOrDefaultAsync(image => image.ProfileId == profileId, cancellationToken);
    }

    // Adds the picture to EF change tracking. IUnitOfWork saves it after the service checks it.
    // G4d: Lägg till bildraden i EF:s ändringsspårning. IUnitOfWork sparar den först efter tjänstens validering.
    public void AddImage(ProfileImage image)
    {
        Context.ProfileImages.Add(image);
    }

    public async Task<IReadOnlyList<Profile>> SearchAsync(string? name, string? normalizedSkill, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // Build the filters before ToListAsync so SQL only returns visible profiles that match the
        // search.
        // G12, VG6: Bygg filtren före ToListAsync så att SQL returnerar just de synliga profiler som matchar sökningen.
        var query = Context.Profiles.VisibleTo(isAuthenticated);
        if (!string.IsNullOrWhiteSpace(name))
        {
            // Matches first name, last name or full name.
            //Matchar förnamn, efternamn eller hela namnet.
            query = query.Where(profile => (profile.FirstName + " " + profile.LastName).Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(normalizedSkill))
        {
            query = query.Where(profile => profile.Skills.Any(skill => skill.NormalizedName.Contains(normalizedSkill)));

        }

        return await query
            .AsNoTracking()
            .OrderBy(profile => profile.LastName)
            .ThenBy(profile => profile.FirstName)
            .ThenBy(profile => profile.Id)
            .ToListAsync(cancellationToken);
    }
}
