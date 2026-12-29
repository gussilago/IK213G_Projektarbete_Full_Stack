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

    public async Task<IReadOnlyList<ProfileSummaryDto>> GetPublicProfilesAsync(int count, CancellationToken cancellationToken = default)
    {
        // TODO G1: Anropa IProfileRepository.GetPublicAsync(count). Repository använder PublicProfiles även för inloggade. Mappa Id, namn och synlighet till ProfileSummaryDto.
        var profiles = await _profileRepository
            .GetPublicAsync(count, cancellationToken);
        return profiles.Select(profile => new ProfileSummaryDto
        {
            Id = profile.Id,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            IsPrivate = profile.IsPrivate,
            ImageData = profile.ProfileImage?.ImageData ?? Array.Empty<byte>()
        }).ToList();

        //throw new NotImplementedException();
    }

    public async Task<ProjectSummaryDto?> GetLatestProjectAsync(CancellationToken cancellationToken = default)
    {
        // TODO G1: Anropa IProjectRepository.GetLatestAsync. Mappa titel, beskrivning, ID och datum till ProjectSummaryDto eller returnera null om inget finns.
        var project = await _projectRepository
            .GetLatestAsync(cancellationToken);

        if (project == null)

        return null;
        

        return new ProjectSummaryDto
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            CreatedAtUtc = project.CreatedAtUtc
        };

        //throw new NotImplementedException();
    }
}
