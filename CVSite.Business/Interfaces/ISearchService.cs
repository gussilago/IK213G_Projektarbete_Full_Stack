using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: kontrakt för namn- och kompetenssökning samt liknande profiler. Web härleder autentiseringsstatus från servern.
public interface ISearchService
{
    // G12: söker namn inom synliga aktiva profiler.
    Task<IReadOnlyList<ProfileSummaryDto>> SearchByNameAsync(string name, bool isAuthenticated, CancellationToken cancellationToken = default);

    // VG6: kombinerar namn och kompetens när båda anges.
    Task<IReadOnlyList<ProfileSummaryDto>> SearchAsync(string? name, string? skill, bool isAuthenticated, CancellationToken cancellationToken = default);

    // VG5: hittar en annan synlig profil med relevant kompetensöverlapp.
    Task<ProfileSummaryDto?> FindSimilarAsync(int profileId, bool isAuthenticated, CancellationToken cancellationToken = default);
}
