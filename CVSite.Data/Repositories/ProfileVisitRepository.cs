using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Data.Repositories;

// Data: frågor mot ProfileVisits. Unikhetsindexet i databasen är sista skyddet mot samtidiga dubbla besök.
public class ProfileVisitRepository : RepositoryBase<ProfileVisit>, IProfileVisitRepository
{
    public ProfileVisitRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<bool> ExistsAsync(int profileId, string visitorKey, CancellationToken cancellationToken = default)
    {
        // TODO VG1: Använd AnyAsync för ProfileId och VisitorKey. Undvik att läsa profilnavigationen.
        throw new NotImplementedException();
    }

    public Task<int> CountAsync(int profileId, CancellationToken cancellationToken = default)
    {
        // TODO VG2: Räkna rader med angivet ProfileId via CountAsync. Business måste ha kontrollerat ägaren innan frågan används.
        throw new NotImplementedException();
    }
}
