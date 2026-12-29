using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Queries;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: Gets projects and visible members, and tracks membership changes. The queries support the
// home page, CV, catalogue and export.
// Methods/Teknik: EF Core, LINQ and Repository Pattern. The details query gets the members with
// the project.
// Data: Hämtar projekt och synliga deltagare och spårar ändringar av medlemskap.
// Teknik: EF Core, LINQ och Repository Pattern. Projektdetaljerna hämtar deltagarna tillsammans med projektet.
// G1, G4e, G8, G9, G10, VG7: Projektfrågor för startsidan, CV:t, katalogen och exporten.
public class ProjectRepository : RepositoryBase<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Looks up only the primary key without loading links. Project details with members need a
        // separate query.
        // Grunduppslag på primärnyckeln utan navigationer. Projektdetaljer med deltagare behöver en explicit fråga.
        return await Context.Projects.FindAsync(new object[] { id }, cancellationToken);
    }

    public Task<Project?> GetWithVisibleParticipantsAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        IQueryable<int> visibleProfileIds = Context.Profiles.VisibleTo(isAuthenticated).Select(p => p.Id);
        return Context.Projects
            .AsNoTracking()
            // Select the project by ID.
            .Where(p => p.Id == id) //Välj projekt baserat på ID.
            // Get only members whose profiles are visible.
            .Include(p => p.Members //Hämta endast medlemar vars profiler är synliga.
                .Where(m => visibleProfileIds
                    .Contains(m.ProfileId)))
            // Get the profiles of those members.
            .ThenInclude(m => m.Profile) //Hämta prfoilerna för de inkluderade medlemar.
            // Return the project if found, null if missing, or throw an exception if more than one
            // project matches.
            .SingleOrDefaultAsync(cancellationToken); //Retunera projektet om det hittas,
                                                      //null om det inte finns,
                                                      //eller undantag om mer än ett projekt hittas.


        // Methods/Teknik: Eager Loading gets the members and profiles with the project. This saves
        // waiting until each link is used. Include() and ThenInclude() load only members with
        // visible profiles and their profile data.
        // TEKNIK eager loading - används istället för lazy loading för att hämta
        // medlemmar och deras profiler tillsammans med projektet.
        // Med metoderna Include() och ThenInclude() hämtas endast
        // medlemmar (inklusive deras profiler) vars profiler är satta till synliga.
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Projects.OrderByDescending(p => p.CreatedAtUtc).ToListAsync(cancellationToken);
    }

    public Task<Project?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        // Sort by ID as well. This gives a clear result if two projects were created at the same
        // time.
        // G1, Web API: Sortera även på ID så att resultatet är entydigt om två projekt skapats samtidigt.
        return Context.Projects
            .AsNoTracking()
            .OrderByDescending(project => project.CreatedAtUtc)
            .ThenByDescending(project => project.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // Filter by CreatedByProfileId to export the projects the owner started. The query does not
    // track the results because export makes no changes.
    // VG7: Filtrera på CreatedByProfileId för export av egna skapade projekt. Läsningen är spårningsfri eftersom exporten inte ändrar projekten.
    public async Task<IReadOnlyList<Project>> GetCreatedByProfileAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return await Context.Projects.AsNoTracking()
            .Where(project => project.CreatedByProfileId == profileId)
            .OrderBy(project => project.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public void AddMembership(ProjectMembership membership)
    {
        // Track the link as new. Business saves it after checking the project ID and profile
        // owner.
        // Kopplingen blir spårad som ny. Business sparar först efter att projekt-ID och profilägare har kontrollerats.
        Context.ProjectMemberships.Add(membership);
    }

    public void RemoveMembership(ProjectMembership membership)
    {
        // Marks a link for deletion while keeping the project and profile. Business saves the
        // change.
        // Markerar en koppling för borttagning, medan projektet och profilen bevaras. Sparandet sker i Business.
        Context.ProjectMemberships.Remove(membership);
    }
}
