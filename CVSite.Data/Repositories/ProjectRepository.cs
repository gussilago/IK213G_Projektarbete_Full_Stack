using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Queries;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: hämtar projekt och medlemskap; tillägg och borttagningar spåras i samma kontext som IUnitOfWork.
public class ProjectRepository : RepositoryBase<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Grunduppslag på primärnyckeln utan navigationer. Projektdetaljer med deltagare behöver en explicit fråga.
        return await Context.Projects.FindAsync(new object[] { id }, cancellationToken);
    }

    public Task<Project?> GetWithVisibleParticipantsAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        IQueryable<int> visibleProfileIds = Context.Profiles.VisibleTo(isAuthenticated).Select(p => p.Id);
        return Context.Projects
            .AsNoTracking()
            .Where(p => p.Id == id) //Välj projekt baserat på ID.
            .Include(p => p.Members //Hämta endast medlemar vars profiler är synliga.
                .Where(m => visibleProfileIds
                    .Contains(m.ProfileId)))
            .ThenInclude(m => m.Profile) //Hämta prfoilerna för de inkluderade medlemar.
            .SingleOrDefaultAsync(cancellationToken); //Retunera projektet om det hittas,
                                                      //null om det inte finns,
                                                      //eller undantag om mer än ett projekt hittas.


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
        // KRAV G1 Web API – sortera även på ID så att resultatet är entydigt om två projekt skapats samtidigt.
        return Context.Projects
            .AsNoTracking()
            .OrderByDescending(project => project.CreatedAtUtc)
            .ThenByDescending(project => project.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // KRAV VG7 – filtrera på CreatedByProfileId för export av egna skapade projekt. Läsningen är spårningsfri eftersom exporten inte ändrar projekten.
    public async Task<IReadOnlyList<Project>> GetCreatedByProfileAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return await Context.Projects.AsNoTracking()
            .Where(project => project.CreatedByProfileId == profileId)
            .OrderBy(project => project.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProjectMembership>> GetMembershipsAsync(int profileId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ProjectMembership> memberships = await Context.ProjectMemberships
            .Where(pm => pm.ProfileId == profileId)
            .Include(p => p.Project).ToListAsync(cancellationToken);
        return memberships;
    }

    public void AddMembership(ProjectMembership membership)
    {
        // Kopplingen blir spårad som ny. Business sparar först efter att projekt-ID och profilägare har kontrollerats.
        Context.ProjectMemberships.Add(membership);
    }

    public void RemoveMembership(ProjectMembership membership)
    {
        // Markerar en koppling för borttagning, medan projektet och profilen bevaras. Sparandet sker i Business.
        Context.ProjectMemberships.Remove(membership);
    }
}
