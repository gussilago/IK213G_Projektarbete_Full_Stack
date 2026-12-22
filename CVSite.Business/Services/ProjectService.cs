using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using CVSite.Data.Repositories;
using System.ComponentModel.DataAnnotations;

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
        // KRAV G10 Web API – mappa projektöversikter. Deltagarlistor hämtas separat vid detaljvisning.
        IReadOnlyList<Project> projects = await _projectRepository.GetAllAsync(cancellationToken);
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
        Profile? visitorProfile = currentUserId is null ? null : await _profileRepository.GetActiveByUserIdAsync(currentUserId, cancellationToken);
        bool isAuthenticated = visitorProfile is not null;

        Project? project = await _projectRepository.GetWithVisibleParticipantsAsync(projectId, isAuthenticated, cancellationToken);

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

    // KRAV G1 Web API – samma projektöversikt kan användas av startsidan och API:t.
    public async Task<ProjectSummaryDto?> GetLatestAsync(CancellationToken cancellationToken = default)
    {
        var project = await _projectRepository.GetLatestAsync(cancellationToken);
        if (project == null)
        {
            return null;
        }

        return new ProjectSummaryDto
        {
            Id = project.Id,
            Title = project.Title,
            Description = project.Description,
            CreatedAtUtc = project.CreatedAtUtc
        };
    }

    public async Task<int> CreateAsync(string userId, ProjectInputDto input, CancellationToken cancellationToken = default)
    {
        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile is null) return 0;


        Project project = new Project
        {
            Title = RequiredText(input.Title, 100, "Title"),
            Description = RequiredText(input.Description, 2000, "Description"),
            CreatedByProfileId = profile.Id,
            CreatedAtUtc = DateTime.UtcNow,
        };

        _projectRepository.Add(project);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return project.Id;
    }

    public async Task EditAsync(int projectId, string userId, ProjectInputDto input, CancellationToken cancellationToken = default)
    {
        if (projectId <= 0)
            throw new ArgumentException("ProjectId must be higher than 0.");

        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile is null)
            throw new KeyNotFoundException("Couldn't find a profile that matched the active user's id.");

        Project? project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
            throw new KeyNotFoundException("Couldn't find a project that matched the provided id.");

        if (profile.Id != project.CreatedByProfileId)
            throw new UnauthorizedAccessException("Your profile id doesn't match the one belonging to the creator of this project.");

        project.Title = RequiredText(input.Title, 100, "Title");
        project.Description = RequiredText(input.Description, 2000, "Description");
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> IsOwnerAsync(int projectId, string userId, CancellationToken cancellationToken = default)
    {
        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId);
        if (profile is null) return false;

        Project? project = await _projectRepository.GetByIdAsync(projectId);
        if (project is null) return false;

        return project.CreatedByProfileId == profile.Id;

    }

    public Task UpdateMembershipsAsync(string userId, IReadOnlyCollection<int> projectIds, CancellationToken cancellationToken = default)
    {
        // TODO G4e: Hämta egen aktiv profil, validera att ID:n är positiva och motsvarar befintliga projekt. Hämta profilens aktuella medlemskap, lägg till eller ta bort enbart dess kopplingar efter jämförelse. Spara sammanhörande ändringar genom IUnitOfWork.
        throw new NotImplementedException();
    }

    private static string RequiredText(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
        {
            throw new ValidationException($"{fieldName} must contain 1 to {maxLength} characters.");
        }
        return value.Trim();
    }
}
