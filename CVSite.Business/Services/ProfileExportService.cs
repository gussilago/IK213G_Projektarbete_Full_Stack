using System.Xml.Serialization;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: hämtar den egna profilens godkända CV och egna skapade projekt till en begränsad exportmodell.
// KRAV VG7 – en begränsad exportmodell byggs från användarens egen CV-data och egenhändigt skapade projekt.
public class ProfileExportService : IProfileExportService
{
    private readonly IProfileService _profileService;
    private readonly IProjectRepository _projectRepository;

    public ProfileExportService(IProfileService profileService, IProjectRepository projectRepository)
    {
        _profileService = profileService;
        _projectRepository = projectRepository;
    }

    // KRAV VG7 – återanvänd tjänstens ägarkontrollerade CV och hämta skapade projekt separat via IProjectRepository.
    public async Task<ProfileExportDto> CreateExportAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await _profileService.GetOwnProfileAsync(userId, cancellationToken);
        if (profile == null)
        {
            throw new KeyNotFoundException("Your active profile could not be found.");
        }

        // CV:t är redan mappat till DTO:er. Identitys konto och autentiseringsfält ingår aldrig i modellen.
        var export = new ProfileExportDto
        {
            FirstName = profile.Profile.FirstName,
            LastName = profile.Profile.LastName,
            Address = profile.Address,
            ContactEmail = profile.ContactEmail,
            PhoneNumber = profile.PhoneNumber,
            IsPrivate = profile.Profile.IsPrivate,
            Skills = profile.Skills,
            Education = profile.Education,
            Experiences = profile.Experiences
        };

        // Egna skapade projekt hämtas oberoende av vilka projekt ägaren har valt att delta i.
        var projects = await _projectRepository.GetCreatedByProfileAsync(profile.Profile.Id, cancellationToken);
        foreach (var project in projects)
        {
            export.CreatedProjects.Add(new ProjectSummaryDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                CreatedAtUtc = project.CreatedAtUtc
            });
        }
        return export;
    }

    // KRAV VG7 – XmlSerializer omvandlar DTO:ns publika egenskaper till XML. MemoryStream samlar bytes i minnet och MVC bestämmer filnamn och nedladdning.
    public byte[] Serialize(ProfileExportDto export)
    {
        var serializer = new XmlSerializer(typeof(ProfileExportDto));
        using var stream = new MemoryStream();
        serializer.Serialize(stream, export);
        return stream.ToArray();
    }
}
