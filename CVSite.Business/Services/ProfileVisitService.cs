using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Business.Services;

// Business: Counts unique visits to a visible profile and gives the count to its owner.
// Methods/Teknik: Repository and Unit of Work. A unique database key prevents duplicate visits.
// Business: Räknar unika besök på en synlig profil och lämnar statistiken till ägaren.
// Teknik: Repository och Unit of Work. Databasens unika nyckel stoppar dubbla besök.
// VG1, VG2, G6, G7, VG3: Registrering och visning av besök.
public class ProfileVisitService : IProfileVisitService
{
    private readonly IProfileVisitRepository _profileVisitRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileVisitService(IProfileVisitRepository profileVisitRepository, IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _profileVisitRepository = profileVisitRepository;
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    // Check the visitor and profile visibility before recording the visit. The repository and Unit
    // of Work wait for the database with async.
    // VG1: Kontrollera besökaren och profilens synlighet före registrering. Anropen väntar asynkront på databasen via repository och Unit of Work.
    public async Task RecordVisitAsync(int profileId, string? currentUserId, string? anonymousVisitorId, CancellationToken cancellationToken = default)
    {
        // A unique visitor is an active Identity account or an anonymous browser with a random
        // cookie ID. Each key counts once per profile. The owner's visits do not count.
        // En unik besökare är ett aktivt Identity-konto eller en anonym webbläsares slumpmässiga cookie-ID.
        // Samma nyckel räknas en gång per profil. Ägarens egna besök räknas inte.
        if (currentUserId != null)
        {
            var visitor = await _profileRepository.GetActiveByUserIdAsync(currentUserId, cancellationToken);
            if (visitor == null)
            {
                return;
            }
        }

        // Only treat the visitor as signed in after checking that they have an active profile.
        // G6, G7, VG3: Autentiseringsstatus används endast efter kontroll av den inloggades aktiva profil.
        bool isAuthenticated = currentUserId != null;
        var profile = await _profileRepository.GetVisibleByIdAsync(profileId, isAuthenticated, cancellationToken);
        if (profile == null || profile.UserId == currentUserId)
        {
            return;
        }

        // The user: and anonymous: prefixes keep Identity IDs and random browser IDs apart.
        // VG1: Prefixen user: och anonymous: skiljer Identity-ID från slumpmässiga webbläsar-ID:n.
        string visitorKey;
        if (currentUserId != null)
        {
            visitorKey = "user:" + currentUserId;
        }
        else
        {
            if (!Guid.TryParse(anonymousVisitorId, out Guid anonymousId))
            {
                return;
            }
            visitorKey = "anonymous:" + anonymousId.ToString("N");
        }

        if (visitorKey.Length > 150)
        {
            return;
        }

        // If the profile ID and visitor key already exist together, the visit was already counted.
        // VG1: En befintlig kombination av profil-ID och besökarnyckel betyder att besöket redan räknats.
        bool alreadyVisited = await _profileVisitRepository.ExistsAsync(profileId, visitorKey, cancellationToken);
        if (alreadyVisited)
        {
            return;
        }

        var visit = new ProfileVisit
        {
            ProfileId = profileId,
            VisitorKey = visitorKey
        };
        _profileVisitRepository.Add(visit);

        try
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Two requests may try to save the same visit at once. The unique database index only
            // lets one succeed. Check whether the other request saved it. Other database errors
            // are still errors.
            // Två samtidiga anrop kan försöka spara samma besök. Databasens unika index tillåter bara ett.
            // Kontrollera om det andra anropet redan sparat besöket. Övriga databasfel ska fortfarande hanteras som fel.
            bool visitWasSaved = await _profileVisitRepository.ExistsAsync(profileId, visitorKey, cancellationToken);
            if (!visitWasSaved)
            {
                throw;
            }

            // The repository stops tracking the failed duplicate so EF does not try to save it
            // again during the same request.
            // VG1: EF får inte försöka spara den misslyckade dubbletten på nytt i samma begäran. Repositoryt avslutar dess ändringsspårning.
            _profileVisitRepository.DiscardPendingVisit(visit);
        }
    }

    // Looks up only the current owner's active profile. The repository counts rows in SQL without
    // showing visitor details.
    // VG2: Slå upp enbart aktuell ägares aktiva profil. Repositoryt räknar rader i SQL utan att besökaruppgifter visas.
    public async Task<int> GetOwnVisitCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            throw new KeyNotFoundException("Your active profile could not be found.");
        }

        return await _profileVisitRepository.CountAsync(profile.Id, cancellationToken);
    }
}
