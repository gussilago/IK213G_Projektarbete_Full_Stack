using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace CVSite.Business.Services;

// Business: Handles projects and memberships and checks who can edit.
// Methods/Teknik: Repository, Dependency Injection and Unit of Work. The controller uses the
// service without making database queries itself.
// Business: Hanterar projekt och projektmedlemskap. Här kontrollerar vi också vem som får redigera.
// Teknik: Repository, Dependency Injection och Unit of Work. Controllern använder tjänsten utan att sköta databasfrågorna själv.
// G4e, G8, G9, G10: Projekt och medlemskap.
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
        // Maps project summaries. Member lists are fetched separately for the details page.
        // G10, Web API: Mappa projektöversikter. Deltagarlistor hämtas separat vid detaljvisning.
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
                IsPrivate = m.Profile.IsPrivate,
                ImageData = m.Profile.ProfileImage?.ImageData ?? Array.Empty<byte>()
            }).ToList()
        };

        return dto;
    }

    // The home page and API can use the same project summary.
    // G1, Web API: Samma projektöversikt kan användas av startsidan och API:t.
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
        {
            throw new ArgumentException("The project ID must be positive.");
        }

        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            throw new KeyNotFoundException("The active profile could not be found.");
        }

        Project? project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            throw new KeyNotFoundException("The project could not be found.");
        }

        if (profile.Id != project.CreatedByProfileId)
        {
            throw new UnauthorizedAccessException("Only the project creator can edit this project.");
        }

        // Check both fields before setting new values on the tracked entity.
        // G9: Validera båda fälten innan den spårade entiteten får nya värden.
        var title = RequiredText(input.Title, 100, "Title");
        var description = RequiredText(input.Description, 2000, "Description");
        project.Title = title;
        project.Description = description;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateMembershipsAsync(string userId, IReadOnlyCollection<int> projectIds, CancellationToken cancellationToken = default)
    {
        // Makes sure the user's profile can be found.
        //Säkerställer att användarens profil kan hittas.
        Profile? profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile is null)
        {
            throw new KeyNotFoundException("The active profile could not be found.");
        }

        // Makes sure all project IDs are positive.
        //Säkerställer att alla projekt ID:n har positiva värden.
        if (projectIds is null || projectIds.Any(x => x <= 0))
        {
            throw new ValidationException("All selected project IDs must be positive.");
        }

        // Makes sure every project ID points to an existing project.
        //Säkerställer att alla projekt ID:n pekar på befintliga projekt.
        IReadOnlyList<Project> projects = await _projectRepository.GetAllAsync(cancellationToken);
        if (projectIds.Any(id => !projects.Any(p => p.Id == id)))
        {
            throw new ValidationException("One or more selected projects do not exist.");
        }

        // Removes previous memberships.
        //Tar bort tidigare medlemskap.
        List<ProjectMembership> membershipsToRemove = profile.ProjectMemberships
        .Where(m => !projectIds.Contains(m.ProjectId)).ToList();
        foreach (ProjectMembership membership in membershipsToRemove)
        {
            _projectRepository.RemoveMembership(membership);
        }

        // Gets the memberships left after removal.
        //Hämtar kvarstående medlemskap efter borttagning.
        List<int> existingProjectIds = profile.ProjectMemberships.Select(m => m.ProjectId).ToList();

        // Stops existing memberships from being added again.
        //Hindrar redan existerande meldemskap från att läggas till igen.
        List<int> idsToAdd = projectIds.Except(existingProjectIds).ToList();

        // Adds new memberships.
        //Lägger till nya meldemskap.
        foreach (int id in idsToAdd)
        {
            ProjectMembership membership = new ProjectMembership
            {
                ProjectId = id,
                ProfileId = profile.Id,
                JoinedAtUtc = DateTime.UtcNow,
            };

            _projectRepository.AddMembership(membership);
        }

        // Save the changes.
        //Spara ändringarna.
        await _unitOfWork.SaveChangesAsync(cancellationToken);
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
