using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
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
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<ProfileSummaryDto>> SearchAsync(string? name, string? skill, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG6: Trimma och normalisera kompetensen, validera båda fält och anropa IProfileRepository.SearchAsync med autentiseringsstatus. Kombinera båda villkor i SQL, mappa resultat till DTO.
        throw new NotImplementedException();
    }

    public Task<ProfileSummaryDto?> FindSimilarAsync(int profileId, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG5: Anropa GetVisibleWithSkillsByIdAsync för utgångsprofilen; returnera null om den inte är synlig.
        // Hämta kandidater med GetVisibleWithSkillsAsync(profileId, isAuthenticated). Jämför Skills.NormalizedName och välj relevant överlapp.
        // Autentiseringsstatus härleds från aktiv serveridentitet. Returnera avgränsad ProfileSummaryDto eller null.
        throw new NotImplementedException();
    }
}
