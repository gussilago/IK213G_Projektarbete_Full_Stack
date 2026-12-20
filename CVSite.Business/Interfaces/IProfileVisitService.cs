namespace CVSite.Business.Interfaces;

// Business: kontrakt för unika CV-besök och ägarens statistik.
public interface IProfileVisitService
{
    // VG1: registrerar ett besök med serverns besökarnyckel efter synlighetskontroll.
    Task RecordVisitAsync(int profileId, string visitorKey, bool isAuthenticated, CancellationToken cancellationToken = default);

    // VG2: returnerar endast aktuell ägares antal unika besök.
    Task<int> GetOwnVisitCountAsync(string userId, CancellationToken cancellationToken = default);
}
