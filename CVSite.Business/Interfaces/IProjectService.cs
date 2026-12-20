using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: samordnar projekt, skaparskap och medlemskap. Alla medlemskapsändringar går genom den här tjänsten.
public interface IProjectService
{
    // G10: hämtar projektkatalog utan obehöriga deltagaruppgifter.
    Task<IReadOnlyList<ProjectSummaryDto>> GetProjectsAsync(CancellationToken cancellationToken = default);

    // G10: hämtar projekt med endast synliga deltagare och redigeringsrätt.
    Task<ProjectDetailsDto?> GetDetailsAsync(int projectId, string? currentUserId, CancellationToken cancellationToken = default);

    // G1: hämtar senaste projektöversikten.
    Task<ProjectSummaryDto?> GetLatestAsync(CancellationToken cancellationToken = default);

    // G8: skapar nytt projekt med serverns autentiserade användare som skapare.
    Task<int> CreateAsync(string userId, ProjectInputDto input, CancellationToken cancellationToken = default);

    // G9: ändrar projekt bara när användaren är skaparen.
    Task EditAsync(int projectId, string userId, ProjectInputDto input, CancellationToken cancellationToken = default);

    // G9: kontrollerar projektets skapare mot användarens aktiva profil.
    Task<bool> IsOwnerAsync(int projectId, string userId, CancellationToken cancellationToken = default);

    // G4e: ändrar endast den inloggade användarens egna medlemskap.
    Task UpdateMembershipsAsync(string userId, IReadOnlyCollection<int> projectIds, CancellationToken cancellationToken = default);
}
