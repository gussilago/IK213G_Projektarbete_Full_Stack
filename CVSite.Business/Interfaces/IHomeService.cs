using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Defines the public profile selection and latest project for the home page.
// Business: kontrakt för startsidans offentliga profilurval och senaste projekt.
public interface IHomeService
{
    // Returns a limited set of active public profiles.
    // G1, G6: Returnerar ett begränsat urval offentliga, aktiva profiler.
    Task<IReadOnlyList<ProfileSummaryDto>> GetPublicProfilesAsync(int count, CancellationToken cancellationToken = default);

    // Returns the latest project, or null if there are no projects.
    // G1: Returnerar senaste projektet eller null om inget finns.
    Task<ProjectSummaryDto?> GetLatestProjectAsync(CancellationToken cancellationToken = default);
}
