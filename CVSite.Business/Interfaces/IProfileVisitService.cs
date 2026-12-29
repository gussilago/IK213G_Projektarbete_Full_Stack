namespace CVSite.Business.Interfaces;

// Business: Defines unique CV visits and owner statistics. Web sends the visitor ID from the
// server. The service checks access and records or counts visits.
// Business: kontrakt för unika CV-besök och ägarens statistik.
// VG1, VG2: Web skickar serverns besöksidentitet. Tjänsten kontrollerar åtkomst och registrerar eller räknar.
public interface IProfileVisitService
{
    // Checks visibility before recording a visit using the server's user ID or an anonymous cookie
    // ID.
    // VG1: Registrerar ett besök med serverns användar-ID eller anonymt cookie-ID efter synlighetskontroll.
    Task RecordVisitAsync(int profileId, string? currentUserId, string? anonymousVisitorId, CancellationToken cancellationToken = default);

    // Returns the unique visit count for the current owner's profile only.
    // VG2: Returnerar endast aktuell ägares antal unika besök.
    Task<int> GetOwnVisitCountAsync(string userId, CancellationToken cancellationToken = default);
}
