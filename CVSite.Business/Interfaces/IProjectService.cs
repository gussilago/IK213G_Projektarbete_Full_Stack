using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Handles projects, who created them and who joined them. All membership changes go
// through this service.
// Business: samordnar projekt, skaparskap och medlemskap. Alla medlemskapsändringar går genom den här tjänsten.
public interface IProjectService
{
    // Gets the project catalogue without member details the visitor cannot see.
    // G10: Hämtar projektkatalog utan obehöriga deltagaruppgifter.
    Task<IReadOnlyList<ProjectSummaryDto>> GetProjectsAsync(CancellationToken cancellationToken = default);

    // Gets a project with visible members and whether the user can edit it.
    // G10: Hämtar projekt med endast synliga deltagare och redigeringsrätt.
    Task<ProjectDetailsDto?> GetDetailsAsync(int projectId, string? currentUserId, CancellationToken cancellationToken = default);

    // Gets the latest project summary.
    // G1: Hämtar senaste projektöversikten.
    Task<ProjectSummaryDto?> GetLatestAsync(CancellationToken cancellationToken = default);

    // Creates a project with the signed-in user as its creator, using the user ID from the server.
    // G8: Skapar nytt projekt med serverns autentiserade användare som skapare.
    Task<int> CreateAsync(string userId, ProjectInputDto input, CancellationToken cancellationToken = default);

    // Edits a project only if the user created it.
    // G9: Ändrar projekt bara när användaren är skaparen.
    Task EditAsync(int projectId, string userId, ProjectInputDto input, CancellationToken cancellationToken = default);

    // Updates only the signed-in user's own memberships.
    // G4e: Ändrar endast den inloggade användarens egna medlemskap.
    Task UpdateMembershipsAsync(string userId, IReadOnlyCollection<int> projectIds, CancellationToken cancellationToken = default);
}
