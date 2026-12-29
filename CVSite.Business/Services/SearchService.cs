using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: Searches by name and skill and picks the best similar profile.
// Methods/Teknik: LINQ, Repository and DTO. The database filters out profiles the visitor cannot
// see.
// Business: Hanterar sökning på namn och kompetenser och väljer bästa profilträffen vid en jämförelse.
// Teknik: LINQ, Repository och DTO. Databasen filtrerar bort profiler som besökaren inte får se.
// G6, G12, VG3, VG5, VG6: Sökning, synlighet och liknande profiler.
public class SearchService : ISearchService
{
    private readonly IProfileRepository _profileRepository;

    public SearchService(IProfileRepository profileRepository)
    {
        _profileRepository = profileRepository;
    }

    public async Task<IReadOnlyList<ProfileSummaryDto>> SearchAsync(string? name, string? skill, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // Trim the search values here. The database uses both when both are filled in.
        // G12, VG6: Vi trimmar sökvärdena här. Databasen söker med båda värdena när båda är ifyllda.
        name = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
        skill = string.IsNullOrWhiteSpace(skill) ? null : skill.Trim().ToUpperInvariant();

        // Same limits as in SearchViewModel.
        //samma begränsningar som i SearchViewModel.
        if ((name is null && skill is null) || name?.Length > 200 || skill?.Length > 100)
        {
            return Array.Empty<ProfileSummaryDto>();
        }

        var profiles = await _profileRepository.SearchAsync(name, skill, isAuthenticated, cancellationToken);

        return profiles
            .Select(ToSummary)
            .ToList();

    }

    public async Task<ProfileSummaryDto?> FindSimilarAsync(int profileId, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // Only compare skills for profiles the visitor can see. The view gets a profile card for
        // the best match.
        // VG5: Jämför bara kompetenser för profiler som besökaren får se. Vyn får ett profilkort för bästa träffen.
        var source = await _profileRepository.GetVisibleWithSkillsByIdAsync(profileId, isAuthenticated, cancellationToken);
        if (source is null || source.Skills.Count == 0)
        {
            return null;
        }

        var sourceSkills = source.Skills.Select(skill => skill.NormalizedName).ToHashSet();
        var candidates = await _profileRepository.GetVisibleWithSkillsAsync(profileId, isAuthenticated, cancellationToken);

        // The most shared skills wins. If tied, pick the fewest other skills, then the lowest ID.
        // Flest gemensamma kompetenser vinner. Vid lika väljs den med minst antal övriga, sedan lägst Id.
        var best = candidates
            .Select(profile => new
            {
                Profile = profile,
                Total = profile.Skills.Select(skill => skill.NormalizedName).Distinct().Count(),
                Shared = profile.Skills.Select(skill => skill.NormalizedName).Distinct().Count(sourceSkills.Contains)
            })
            .Where(match => match.Shared > 0)
            .OrderByDescending(match => match.Shared)
            .ThenBy(match => match.Total - match.Shared)
            .ThenBy(match => match.Profile.Id)
            .FirstOrDefault();

        return best is null ? null : ToSummary(best.Profile);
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
