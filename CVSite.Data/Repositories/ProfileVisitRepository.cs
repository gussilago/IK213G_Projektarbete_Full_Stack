using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: frågor mot ProfileVisits. Unikhetsindexet i databasen är sista skyddet mot samtidiga dubbla besök.
// KRAV VG1 VG2 – kontrollera unik besöksnyckel, räkna besök och hantera osparade dubbletter.
public class ProfileVisitRepository : RepositoryBase<ProfileVisit>, IProfileVisitRepository
{
    public ProfileVisitRepository(ApplicationDbContext context) : base(context)
    {
    }

    // KRAV VG1 – AnyAsync översätts till en existenskontroll i SQL för kombinationen ProfileId och VisitorKey.
    public Task<bool> ExistsAsync(int profileId, string visitorKey, CancellationToken cancellationToken = default)
    {
        return Context.ProfileVisits.AnyAsync(visit => visit.ProfileId == profileId && visit.VisitorKey == visitorKey, cancellationToken);
    }

    // KRAV VG2 – CountAsync räknar profilens besök i databasen utan att hämta alla poster till minnet.
    public Task<int> CountAsync(int profileId, CancellationToken cancellationToken = default)
    {
        return Context.ProfileVisits.CountAsync(visit => visit.ProfileId == profileId, cancellationToken);
    }

    // KRAV VG1 – Detached betyder att EF slutar spåra det osparade objektet. Det andra anropets redan lagrade besök finns kvar.
    public void DiscardPendingVisit(ProfileVisit visit)
    {
        // EF ska sluta spåra det misslyckade tillägget. Den redan sparade databasraden påverkas inte.
        Context.Entry(visit).State = EntityState.Detached;
    }
}
