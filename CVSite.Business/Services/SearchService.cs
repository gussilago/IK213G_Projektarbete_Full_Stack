using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: samordnar sökfrågor och DTO-mappning. ProfileRepository filtrerar i SQL för att skydda synlighet och undvika att läsa hela databasen.
public class SearchService : ISearchService
{
    private readonly IProfileRepository _profileRepository;

    public SearchService(IProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    public Task<IReadOnlyList<ProfileSummaryDto>> SearchByNameAsync(string name, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO G12: Trimma och validera namnvärdet. Anropa IProfileRepository.SearchAsync med namn och null för kompetens; mappa synliga profiler till ProfileSummaryDto.
        return SearchAsync(name, null, isAuthenticated, cancellationToken);

        //throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<ProfileSummaryDto>> SearchAsync(string? name, string? skill, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG6: Trimma och normalisera kompetensen, validera båda fält och anropa IProfileRepository.SearchAsync med autentiseringsstatus. Kombinera båda villkor i SQL, mappa resultat till DTO.
        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        skill = string.IsNullOrWhiteSpace(skill) ? null : skill.Trim().ToUpperInvariant();

        //samma begränsningar som i SearchViewModel.
        if ((name is null && skill is null) || name?.Length > 200 || skill?.Length > 100)
        {
            return Array.Empty<ProfileSummaryDto>();
        }

        var profiles = await _profileRepository.SearchAsync(name, skill, isAuthenticated, cancellationToken);

        return profiles
            .Select(ToSummary)
            .ToList();


        /*.Select(profile => new ProfileSummaryDto
          {
              Id = profile.Id,
              FirstName = profile.FirstName,
              LastName = profile.LastName,
              IsPrivate = profile.IsPrivate
          })
          .ToList();*/
        //throw new NotImplementedException();
    }

    public async Task<ProfileSummaryDto?> FindSimilarAsync(int profileId, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG5: Anropa GetVisibleWithSkillsByIdAsync för utgångsprofilen; returnera null om den inte är synlig.
        // Hämta kandidater med GetVisibleWithSkillsAsync(profileId, isAuthenticated). Jämför Skills.NormalizedName och välj relevant överlapp.
        // Autentiseringsstatus härleds från aktiv serveridentitet. Returnera avgränsad ProfileSummaryDto eller null.
        var source = await _profileRepository.GetVisibleWithSkillsByIdAsync(profileId, isAuthenticated, cancellationToken);
        if (source is null || source.Skills.Count == 0)
        {
            return null;
        }

        var sourceSkills = source.Skills.Select(skill => skill.NormalizedName).ToHashSet();
        var candidates = await _profileRepository.GetVisibleWithSkillsAsync(profileId, isAuthenticated, cancellationToken);

        // Flest gemensamma kompetenser vinner. Vid lika väljs den med minst antal övriga, sedan lägst Id.
        var best = candidates
            .Select(Profile => new
            {
                Profile = Profile,
                Total = Profile.Skills.Select(skill => skill.NormalizedName).Distinct().Count(),
                Shared = Profile.Skills.Select(skill => skill.NormalizedName).Distinct().Count(sourceSkills.Contains)
            })
            .Where(match => match.Shared > 0)
            .OrderByDescending(match => match.Shared)
            .ThenBy(match => match.Total - match.Shared)
            .ThenBy(match => match.Profile.Id)
            .FirstOrDefault();

        return best is null ? null : ToSummary(best.Profile);

        //throw new NotImplementedException();
    }
    private static ProfileSummaryDto ToSummary(Profile profile)
    {
        return new ProfileSummaryDto
        {
            Id = profile.Id,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            IsPrivate = profile.IsPrivate,
            ImageData = profile.ProfileImage?.ImageData ?? Array.Empty<byte>()
        };
    }
}
