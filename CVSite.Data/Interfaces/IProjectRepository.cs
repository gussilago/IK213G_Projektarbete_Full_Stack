using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: Defines project and membership queries. Business handles ownership, visibility and
// membership changes.
// Data: projekt- och medlemskapsfrågor. Business styr ägarskap, synlighet och ändringar av medlemskap.
public interface IProjectRepository
{
    // Gets basic data for the project ID. FindAsync does not guarantee that Members or other links
    // are loaded.
    // Hämtar basuppgifter för angivet projekt-ID. FindAsync garanterar inte att Members eller andra navigationer laddas.
    Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Gets a project with Members and their Profile for active, visible participants.
    // isAuthenticated comes from the active server identity. Business checks the creator
    // separately.
    // Hämtar ett projekt med Members och tillhörande Profile för synliga, aktiva deltagare.
    // isAuthenticated kommer från aktiv serveridentitet; skaparskap kontrolleras separat i Business.
    Task<Project?> GetWithVisibleParticipantsAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Gets basic data for the project list.
    // Hämtar projektlistans basuppgifter.
    Task<IReadOnlyList<Project>> GetAllAsync(CancellationToken cancellationToken = default);

    // Gets the most recently created project.
    // Hämtar det senast skapade projektet.
    Task<Project?> GetLatestAsync(CancellationToken cancellationToken = default);

    // Gets projects the given profile created, including for export.
    // Hämtar projekt som den angivna profilen har skapat, bland annat till export.
    Task<IReadOnlyList<Project>> GetCreatedByProfileAsync(int profileId, CancellationToken cancellationToken = default);

    // Marks a new project to be added.
    // Markerar nytt projekt för infogning.
    void Add(Project project);

    // Marks a new profile and project link to be added.
    // Markerar en ny koppling mellan profil och projekt.
    void AddMembership(ProjectMembership membership);

    // Marks an existing link to be deleted.
    // Markerar en befintlig koppling för borttagning.
    void RemoveMembership(ProjectMembership membership);
}
