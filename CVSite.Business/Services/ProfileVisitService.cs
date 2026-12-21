using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Business.Services;

// Business: registrerar externa besök först efter profilens synlighetskontroll.
// KRAV VG1 VG2 G6 G7 VG3 – registrera unika tillåtna besök och lämna statistik enbart till ägaren.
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

    // KRAV VG1 – kontrollera besökaren och profilens synlighet före registrering. Anropen väntar asynkront på databasen via repository och Unit of Work.
    public async Task RecordVisitAsync(int profileId, string? currentUserId, string? anonymousVisitorId, CancellationToken cancellationToken = default)
    {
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

        // KRAV G6 G7 VG3 – autentiseringsstatus används endast efter kontroll av den inloggades aktiva profil.
        bool isAuthenticated = currentUserId != null;
        var profile = await _profileRepository.GetVisibleByIdAsync(profileId, isAuthenticated, cancellationToken);
        if (profile == null || profile.UserId == currentUserId)
        {
            return;
        }

        // KRAV VG1 – prefixen user: och anonymous: skiljer Identity-ID från slumpmässiga webbläsar-ID:n.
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

        // KRAV VG1 – en befintlig kombination av profil-ID och besökarnyckel betyder att besöket redan räknats.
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
            // Två samtidiga anrop kan försöka spara samma besök. Databasens unika index tillåter bara ett.
            // Kontrollera om det andra anropet redan sparat besöket. Övriga databasfel ska fortfarande hanteras som fel.
            bool visitWasSaved = await _profileVisitRepository.ExistsAsync(profileId, visitorKey, cancellationToken);
            if (!visitWasSaved)
            {
                throw;
            }

            // KRAV VG1 – EF får inte försöka spara den misslyckade dubbletten på nytt i samma begäran. Repositoryt avslutar dess ändringsspårning.
            _profileVisitRepository.DiscardPendingVisit(visit);
        }
    }

    // KRAV VG2 – slå upp enbart aktuell ägares aktiva profil. Repositoryt räknar rader i SQL utan att besökaruppgifter visas.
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
