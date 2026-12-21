using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: frågor och registrering av unika besök. Business kontrollerar profilens synlighet respektive statistikens ägare.
// KRAV VG1 VG2 – kontrakt för kontroll och räkning av besök. Business avgör när ändringar ska sparas.
public interface IProfileVisitRepository
{
    // Kontrollerar om samma besökarnyckel redan förekommer för en profil.
    Task<bool> ExistsAsync(int profileId, string visitorKey, CancellationToken cancellationToken = default);

    // Räknar registrerade unika besök för angiven profil.
    Task<int> CountAsync(int profileId, CancellationToken cancellationToken = default);

    // Markerar ett nytt unikt besök för lagring.
    void Add(ProfileVisit visit);

    // Avbryter ett osparat tillägg när samma besök redan sparats av ett annat anrop.
    void DiscardPendingVisit(ProfileVisit visit);
}
