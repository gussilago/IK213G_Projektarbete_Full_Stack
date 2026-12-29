using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: Saves and counts visits. The unique database index blocks duplicates if two requests
// arrive at once.
// Methods/Teknik: EF Core and Repository Pattern.
// Data: Sparar och räknar besök. Databasens unika index stoppar dubbletter när två anrop sker samtidigt.
// Teknik: EF Core och Repository Pattern.
// VG1, VG2: Registrering och statistik för profilbesök.
public class ProfileVisitRepository : RepositoryBase<ProfileVisit>, IProfileVisitRepository
{
    public ProfileVisitRepository(ApplicationDbContext context) : base(context)
    {
    }

    // AnyAsync checks in SQL whether ProfileId and VisitorKey already exist together.
    // VG1: AnyAsync översätts till en existenskontroll i SQL för kombinationen ProfileId och VisitorKey.
    public Task<bool> ExistsAsync(int profileId, string visitorKey, CancellationToken cancellationToken = default)
    {
        return Context.ProfileVisits.AnyAsync(visit => visit.ProfileId == profileId && visit.VisitorKey == visitorKey, cancellationToken);
    }

    // CountAsync counts visits in the database without loading all the rows into memory.
    // VG2: CountAsync räknar profilens besök i databasen utan att hämta alla poster till minnet.
    public Task<int> CountAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileVisits.CountAsync(visit => visit.ProfileId == profileId, cancellationToken);
    }

    // Detached tells EF to stop tracking the unsaved object. The visit saved by the other request
    // stays.
    // VG1: Detached betyder att EF slutar spåra det osparade objektet. Det andra anropets redan lagrade besök finns kvar.
    public void DiscardPendingVisit(ProfileVisit visit)
    {
        // EF should stop tracking the failed addition. The saved row stays in the database.
        // EF ska sluta spåra det misslyckade tillägget. Den redan sparade databasraden påverkas inte.
        Context.Entry(visit).State = EntityState.Detached;
    }
}
