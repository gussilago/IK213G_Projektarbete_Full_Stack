using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: Gets the profile selection and latest project for the home page.
// Methods/Teknik: Repository and DTO. The home page and API use the same project service.
// Business: Tar fram profilurvalet och det senaste projektet för startsidan.
// Teknik: Repository och DTO. Vi använder samma projekttjänst som API:t.
// G1, G6: Offentliga profiler och senaste projektet.
public class HomeService : IHomeService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IProjectService _projectService;

    public HomeService(IProfileRepository profileRepository, IProjectService projectService)
    {
        _profileRepository = profileRepository;
        _projectService = projectService;
    }

    public async Task<IReadOnlyList<ProfileSummaryDto>> GetPublicProfilesAsync(int count, CancellationToken cancellationToken = default)
    {
        // The repository filters and limits the profiles in SQL before Business maps the profile
        // cards.
        // G1, G6: Repositoryt filtrerar och begränsar urvalet i SQL innan Business mappar profilkorten.
        var profiles = await _profileRepository.GetPublicAsync(count, cancellationToken);
        return profiles.Select(profile => new ProfileSummaryDto
        {
            Id = profile.Id,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            IsPrivate = profile.IsPrivate,
            ImageData = profile.ProfileImage?.ImageData ?? Array.Empty<byte>()
        }).ToList();
    }

    public Task<ProjectSummaryDto?> GetLatestProjectAsync(CancellationToken cancellationToken = default)
    {
        // The home page and API use IProjectService for the same project order and summary.
        // G1, Web API: IProjectService ger startsidan och API:t samma sortering och projektöversikt.
        return _projectService.GetLatestAsync(cancellationToken);
    }
}
