using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: Defines how to check, record and count unique visits. Business checks profile visibility
// or who owns the statistics and decides when to save changes.
// Data: frågor och registrering av unika besök. Business kontrollerar profilens synlighet respektive statistikens ägare.
// VG1, VG2: Kontrakt för kontroll och räkning av besök. Business avgör när ändringar ska sparas.
public interface IProfileVisitRepository
{
    // Checks if the visitor key already exists for a profile.
    // Kontrollerar om samma besökarnyckel redan förekommer för en profil.
    Task<bool> ExistsAsync(int profileId, string visitorKey, CancellationToken cancellationToken = default);

    // Counts unique visits for the given profile.
    // Räknar registrerade unika besök för angiven profil.
    Task<int> CountAsync(int profileId, CancellationToken cancellationToken = default);

    // Marks a new unique visit to be saved.
    // Markerar ett nytt unikt besök för lagring.
    void Add(ProfileVisit visit);

    // Drops an unsaved visit if another request already saved it.
    // Avbryter ett osparat tillägg när samma besök redan sparats av ett annat anrop.
    void DiscardPendingVisit(ProfileVisit visit);
}
