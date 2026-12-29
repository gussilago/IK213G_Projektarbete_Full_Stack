using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Defines search by name and skill, and finds similar profiles. Web checks on the server
// whether the visitor is signed in.
// Business: kontrakt för namn- och kompetenssökning samt liknande profiler. Web härleder autentiseringsstatus från servern.
public interface ISearchService
{
    // Searches by name, by skill or by both.
    // G12, VG6: Söker på namn, kompetens eller båda.
    Task<IReadOnlyList<ProfileSummaryDto>> SearchAsync(string? name, string? skill, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Finds another visible profile with skills in common.
    // VG5: Hittar en annan synlig profil med relevant kompetensöverlapp.
    Task<ProfileSummaryDto?> FindSimilarAsync(int profileId, bool isAuthenticated, CancellationToken cancellationToken = default);
}
