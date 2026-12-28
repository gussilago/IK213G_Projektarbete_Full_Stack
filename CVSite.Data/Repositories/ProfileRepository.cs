using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Queries;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: samlar profilfrågor. Lazy loading hämtar virtuella navigationsegenskaper när Business använder dem.
// KRAV G4b G4c G4d G5 G6 G7 VG3 – profiluppslag, CV-relationer och bilder.
// TEKNIK EF Core – repositoryt bygger LINQ-frågor. Async-metoder kör SQL-frågorna asynkront och CancellationToken förs vidare till EF.
public class ProfileRepository : RepositoryBase<Profile>, IProfileRepository
{
    public ProfileRepository(ApplicationDbContext context) : base(context)
    {
    }

    // TEKNIK FindAsync – grunduppslag på primärnyckel. Tjänsten behöver göra synlighetskontroll när informationen används för CV-visning.
    public async Task<Profile?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // FindAsync hämtar på primärnyckeln och kan återanvända en redan spårad entitet.
        // Navigationer som User och Skills laddas vid åtkomst genom lazy loading. Business kontrollerar åtkomst.
        return await Context.Profiles.FindAsync(new object[] { id }, cancellationToken);
    }

    // KRAV G3 – koppla Identity-användarens UserId till den unika profilraden.
    public Task<Profile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        // UserId är unikt, därför kan SingleOrDefaultAsync returnera högst en profil. Används för kontokoppling.
        return Context.Profiles.SingleOrDefaultAsync(profile => profile.UserId == userId, cancellationToken);
    }

    // KRAV G4b G4c G4d VG3 – uppslag av en aktiv ägare via Identity-ID, med aktivitetskontrollen i SQL.
    public Task<Profile?> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        // EF översätter User.IsActive till SQL utan att User-navigationen behöver laddas.
        // Hämta endast en aktiv profil för den serveridentifierade användaren.
        return Context.Profiles.SingleOrDefaultAsync(profile => profile.UserId == userId && profile.User.IsActive, cancellationToken);
    }

    // KRAV G1 G6 VG3 – startsidans urval består alltid av aktiva, offentliga profiler. Take begränsar antalet i SQL innan ToListAsync.
    public async Task<IReadOnlyList<Profile>> GetPublicAsync(int count, CancellationToken cancellationToken = default)
    {
        // Startsidan använder alltid aktiva och offentliga profiler, även för inloggade.
        return await Context.Profiles.PublicProfiles()
            .AsNoTracking()
            .OrderByDescending(profile => profile.CreatedAtUtc)
            .ThenByDescending(profile => profile.Id)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    // KRAV G6 G7 VG3 – synliga profiler för anonym respektive inloggad besökare. AsNoTracking används eftersom listan ska läsas, inte ändras.
    public async Task<IReadOnlyList<Profile>> GetVisibleAsync(bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        return await Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    // KRAV G6 G7 VG1 VG3 – en profils ID kombineras med det gemensamma filtret innan grunduppgifterna lämnas till Business.
    public Task<Profile?> GetVisibleByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        return Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .SingleOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    public Task<Profile?> GetVisibleWithSkillsByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG5: Använd VisibleTo, Include för Skills och FirstOrDefaultAsync med angivet ID.
        // Hämta utgångsprofilen direkt i SQL, utan att läsa samtliga profiler eller ladda User och bildbytes.
        return Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .Include(profile => profile.Skills)
            .FirstOrDefaultAsync(profile => profile.Id == id, cancellationToken);

        //throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<Profile>> GetVisibleWithSkillsAsync(int excludedProfileId, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG5: Använd VisibleTo, filtrera bort excludedProfileId och ladda Skills med Include innan ToListAsync.
        // Business jämför kompetenser hos de synliga kandidaterna. Ladda inte User eller bildbytes.
        return await Context.Profiles.VisibleTo(isAuthenticated)
            .AsNoTracking()
            .Where(profile => profile.Id != excludedProfileId)
            .Include(profile => profile.Skills)
            .ToListAsync(cancellationToken);

        //throw new NotImplementedException();
    }

    // KRAV G4c G5 G7 – hämta en synlig profil vars CV-relationer kan laddas när Business använder dem.
    public Task<Profile?> GetWithCvAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TEKNIK lazy loading – hämta profilen först och låt EF hämta Skills, Education, Experiences och ProjectMemberships vid åtkomst.
        // Kontexten spårar entiteten under begäran. Bildbytes hämtas separat och endast vid behov.
        return Context.Profiles.VisibleTo(isAuthenticated)
            .SingleOrDefaultAsync(profile => profile.Id == id, cancellationToken);
    }

    // KRAV G4d G5 – AnyAsync testar bildförekomst i SQL utan att hämta den stora byte-arrayen.
    public Task<bool> HasImageAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileImages.AnyAsync(image => image.ProfileId == profileId, cancellationToken);
    }

    // KRAV G4d G5 G6 G7 – hämta bildens bytes eller spårade bildrad efter Business ägar- eller synlighetskontroll.
    public Task<ProfileImage?> GetImageAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileImages.SingleOrDefaultAsync(image => image.ProfileId == profileId, cancellationToken);
    }

    // KRAV G4d – lägg till bildraden i EF:s ändringsspårning. IUnitOfWork sparar den först efter tjänstens validering.
    public void AddImage(ProfileImage image)
    {
        Context.ProfileImages.Add(image);
    }

    public async Task<IReadOnlyList<Profile>> SearchAsync(string? name, string? normalizedSkill, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO G12/VG6: Börja med VisibleTo. Lägg till Where för namn och Any på Skills.NormalizedName när respektive sökvärde finns.
        // Materialisera först efter filtrering. Skills kan användas i SQL-villkoret utan att samlingen laddas.
        var query = Context.Profiles.VisibleTo(isAuthenticated);
        if (!string.IsNullOrWhiteSpace(name))
        {
            //Matchar förnamn, efternamn eller hela namnet.
            query = query.Where(profile => (profile.FirstName + " " + profile.LastName).Contains(name));
        }

        if (!string.IsNullOrWhiteSpace(normalizedSkill))
        {
            query = query.Where(profile => profile.Skills.Any(skill => skill.NormalizedName.Contains(normalizedSkill)));

        }

        return await query
            .AsNoTracking()
            .OrderBy(Profile => Profile.LastName)
            .ThenBy(Profile => Profile.FirstName)
            .ThenBy(Profile => Profile.Id)
            .ToListAsync(cancellationToken);


        //throw new NotImplementedException();
    }
}
