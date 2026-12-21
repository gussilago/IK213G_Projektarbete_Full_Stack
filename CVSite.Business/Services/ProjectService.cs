using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Repositories;

namespace CVSite.Business.Services;

// Business: hanterar projektskaparens rättigheter och profilernas deltagande. Projekt- och profilrepositories hämtar entiteter;
// IUnitOfWork samordnar ändringar och DTO:er returneras efter synlighetskontroll.
public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProjectService(IProjectRepository projectRepository, IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _projectRepository = projectRepository;
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProjectSummaryDto>> GetProjectsAsync(CancellationToken cancellationToken = default)
    {
        // TODO G10: Anropa IProjectRepository.GetAllAsync och mappa respektive projekt till ProjectSummaryDto. Deltagarlistor hämtas separat vid detaljvisning.
        IReadOnlyList<Project> projects = await _projectRepository.GetAllAsync();
        IReadOnlyList<ProjectSummaryDto> dtos = projects.Select(p => new ProjectSummaryDto
        {
            Id = p.Id,
            Title = p.Title,
            Description = p.Description,
            CreatedAtUtc = p.CreatedAtUtc
        }).ToList();

        return dtos;
    }

    public async Task<ProjectDetailsDto?> GetDetailsAsync(int projectId, string? currentUserId, CancellationToken cancellationToken = default)
    {
        // TODO G10/G9: Hämta eventuell aktiv besökarprofil med GetActiveByUserIdAsync via serverns currentUserId.
        // Anropa IProjectRepository.GetWithVisibleParticipantsAsync med autentiseringsstatus; repositoryt laddar endast synliga aktiva deltagare.
        // Jämför aktiv besökarprofils ID med CreatedByProfileId för CanEdit. Mappa bara projektfält och tillåtna profilöversikter till ProjectDetailsDto.
        //Klar

        Profile? visitorProfile = currentUserId is null ? null : await _profileRepository.GetActiveByUserIdAsync(currentUserId);
        bool isAuthenticated = currentUserId is not null;

        Project? project = await _projectRepository.GetWithVisibleParticipantsAsync(projectId, isAuthenticated);

        if (project is null) return null;

        bool canEdit = visitorProfile is not null && visitorProfile.Id == project.CreatedByProfileId;

        ProjectDetailsDto dto = new ProjectDetailsDto
        {
            Project = new ProjectSummaryDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                CreatedAtUtc = project.CreatedAtUtc,
            },
            CanEdit = canEdit,
            Participants = project.Members.Select(m => new ProfileSummaryDto
            {
                Id = m.ProfileId,
                FirstName = m.Profile.FirstName,
                LastName = m.Profile.LastName,
                IsPrivate = m.Profile.IsPrivate
            }).ToList()
        };

        return dto;
    }

    public Task<ProjectSummaryDto?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        // TODO G1: Anropa IProjectRepository.GetLatestAsync och mappa översikten eller returnera null.
        throw new NotImplementedException();
    }

    public async Task<int> CreateAsync(string userId, ProjectInputDto input, CancellationToken cancellationToken = default)
    {
        // TODO G8: Hämta aktiv skaparprofil via serverns userId, validera titel och beskrivning, skapa projekt med profilen som skapare och serverns UTC-tid. Lägg till och spara, returnera det nya ID:t.
        //Klar
        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile is null) return 0;


        Project project = new Project
        {
            Title = input.Title,
            Description = input.Description,
            CreatedByProfileId = profile.Id,
            CreatedAtUtc = DateTime.UtcNow,
        };

        _projectRepository.Add(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project.Id;
    }

    public Task EditAsync(int projectId, string userId, ProjectInputDto input, CancellationToken cancellationToken = default)
    {
        // TODO G9: Kräv projectId > 0. Hämta aktiva profilen och projektet, jämför CreatedByProfileId.
        // Validera titel/beskrivning och ändra enbart dessa hos tillåten ägare. Spara med IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task<bool> IsOwnerAsync(int projectId, string userId, CancellationToken cancellationToken = default)
    {
        // TODO G9: Hämta serverns aktiva profil och projekt, returnera true endast om de finns och CreatedByProfileId motsvarar profilen.
        throw new NotImplementedException();
    }

    public Task UpdateMembershipsAsync(string userId, IReadOnlyCollection<int> projectIds, CancellationToken cancellationToken = default)
    {
        // TODO G4e: Hämta egen aktiv profil, validera att ID:n är positiva och motsvarar befintliga projekt. Hämta profilens aktuella medlemskap, lägg till eller ta bort enbart dess kopplingar efter jämförelse. Spara sammanhörande ändringar genom IUnitOfWork.
        throw new NotImplementedException();
    }
}
