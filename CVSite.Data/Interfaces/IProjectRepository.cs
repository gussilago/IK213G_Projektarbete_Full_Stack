using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: projekt- och medlemskapsfrågor. Business styr ägarskap, synlighet och ändringar av medlemskap.
public interface IProjectRepository
{
    // Hämtar basuppgifter för angivet projekt-ID. FindAsync garanterar inte att Members eller andra navigationer laddas.
    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Hämtar ett projekt med Members och tillhörande Profile för synliga, aktiva deltagare.
    // isAuthenticated kommer från aktiv serveridentitet; skaparskap kontrolleras separat i Business.
    Task<Project?> GetWithVisibleParticipantsAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Hämtar projektlistans basuppgifter.
    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);

    // Hämtar det senast skapade projektet.
    Task<Project?> GetLatestAsync(CancellationToken cancellationToken = default);

    // Hämtar projekt som den angivna profilen har skapat, bland annat till export.
    Task<IReadOnlyList<Project>> GetCreatedByProfileAsync(int profileId, CancellationToken cancellationToken = default);

    // Markerar nytt projekt för infogning.
    void Add(Project project);

    // Hämtar en profils medlemskap med nödvändiga projektrelationer.
    Task<IReadOnlyList<ProjectMembership>> GetMembershipsAsync(int profileId, CancellationToken cancellationToken = default);

    // Markerar en ny koppling mellan profil och projekt.
    void AddMembership(ProjectMembership membership);

    // Markerar en befintlig koppling för borttagning.
    void RemoveMembership(ProjectMembership membership);
}
