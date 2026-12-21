namespace CVSite.Business.Interfaces;

// Business: kontrakt för unika CV-besök och ägarens statistik.
// KRAV VG1 VG2 – Web skickar serverns besöksidentitet. Tjänsten kontrollerar åtkomst och registrerar eller räknar.
public interface IProfileVisitService
{
    // VG1: registrerar ett besök med serverns användar-ID eller anonymt cookie-ID efter synlighetskontroll.
    Task RecordVisitAsync(int profileId, string? currentUserId, string? anonymousVisitorId, CancellationToken cancellationToken = default);

    // VG2: returnerar endast aktuell ägares antal unika besök.
    Task<int> GetOwnVisitCountAsync(string userId, CancellationToken cancellationToken = default);
}
