using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: kontrakt för startsidans offentliga profilurval och senaste projekt.
public interface IHomeService
{
    // G1: returnerar ett begränsat urval offentliga aktiva profiler.
    Task<IReadOnlyList<ProfileSummaryDto>> GetPublicProfilesAsync(int count, CancellationToken cancellationToken = default);

    // G1: returnerar senaste projektet eller null om inget finns.
    Task<ProjectSummaryDto?> GetLatestProjectAsync(CancellationToken cancellationToken = default);
    //Task<List<ProfileSummaryDto>> GetPublicProfilesAsync();
}
