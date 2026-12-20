using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: samordnar startsidans två listor genom repositories och returnerar avgränsade DTO:er till HomeController.
public class HomeService : IHomeService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IProjectRepository _projectRepository;

    public HomeService(IProfileRepository profileRepository, IProjectRepository projectRepository)
    {
        _profileRepository = profileRepository;
        _projectRepository = projectRepository;
    }

    public Task<IReadOnlyList<ProfileSummaryDto>> GetPublicProfilesAsync(int count, CancellationToken cancellationToken = default)
    {
        // TODO G1: Anropa IProfileRepository.GetPublicAsync(count). Repository använder PublicProfiles även för inloggade. Mappa Id, namn och synlighet till ProfileSummaryDto.
        throw new NotImplementedException();
    }

    public Task<ProjectSummaryDto?> GetLatestProjectAsync(CancellationToken cancellationToken = default)
    {
        // TODO G1: Anropa IProjectRepository.GetLatestAsync. Mappa titel, beskrivning, ID och datum till ProjectSummaryDto eller returnera null om inget finns.
        throw new NotImplementedException();
    }
}
