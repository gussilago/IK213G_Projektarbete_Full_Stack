using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: avgör om ett CV-besök får registreras och om statistik får visas. Profil- och besöksrepositories sköter respektive fråga.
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

    public Task RecordVisitAsync(int profileId, string visitorKey, bool isAuthenticated, CancellationToken cancellationToken = default)
    {
        // TODO VG1: Anropa GetVisibleByIdAsync(profileId, isAuthenticated) med serverns aktiva autentiseringsstatus. Avbryt om profilen inte får visas.
        // Bestäm gemensamt en stabil besöksidentifierare för både inloggade och anonyma. Samma besökare ska få samma serverbestämda nyckel vid återbesök.
        // Kontrollera ExistsAsync, lägg till ProfileVisit endast vid nytt besök och spara. Hantera eventuellt samtidigt dubblettförsök med det unika databasindexet.
        throw new NotImplementedException();
    }

    public Task<int> GetOwnVisitCountAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO VG2: Hämta aktiv profil från serverns userId via GetActiveByUserIdAsync. Returnera IProfileVisitRepository.CountAsync
        // för just profilens ID. Det unika indexet ska säkerställa att varje besöksnyckel räknas en gång per profil.
        throw new NotImplementedException();
    }
}
