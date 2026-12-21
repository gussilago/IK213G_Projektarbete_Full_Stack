using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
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
        // TODO G10: Filtrera projektet på ID och bygg en fråga med synliga profil-ID:n från ProfileQueries.VisibleTo.
        // Ladda endast deras Members med filtrerad Include och ThenInclude för Profile. Läs aktiv status i SQL-filtret,
        // utan att ladda Identity-entiteten. Använd AsNoTracking vid detaljvisning så att spårade medlemskap inte tillkommer.
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO G10: Hämta projektlistans översiktsfält med ToListAsync efter lämplig sortering. Deltagare hämtas i detaljfrågan och filtreras med besökarens synlighetsregel.
        throw new NotImplementedException();
    }

    public Task<Project?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        // TODO G1: Sortera CreatedAtUtc och därefter Id fallande och returnera FirstOrDefaultAsync. Senast skapade projekt ska vara entydigt.
        throw new NotImplementedException();
    }

    // KRAV VG7 – filtrera på CreatedByProfileId för export av egna skapade projekt. Läsningen är spårningsfri eftersom exporten inte ändrar projekten.
    public async Task<IReadOnlyList<Project>> GetCreatedByProfileAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return await Context.Projects.AsNoTracking()
            .Where(project => project.CreatedByProfileId == profileId)
            .OrderBy(project => project.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<IReadOnlyList<ProjectMembership>> GetMembershipsAsync(int profileId, CancellationToken cancellationToken = default)
    {
        // TODO G4e/G5: Filtrera på ProfileId. Hämta Project med Include när projektinformation behövs i CV:t.
        throw new NotImplementedException();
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
