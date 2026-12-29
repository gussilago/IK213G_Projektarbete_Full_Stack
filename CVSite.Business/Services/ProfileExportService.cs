using System.Xml.Serialization;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: Collects the owner's CV, image and projects for XML export.
// Methods/Teknik: DTO and XmlSerializer. We reuse the profile service's owner and image checks.
// Business: Samlar ägarens CV, bild och projekt till XML-exporten.
// Teknik: DTO och XmlSerializer. Vi återanvänder profiltjänstens ägar- och bildkontroller.
// VG7: Export av det egna CV:t.
public class ProfileExportService : IProfileExportService
{
    private readonly IProfileService _profileService;
    private readonly IProjectRepository _projectRepository;

    public ProfileExportService(IProfileService profileService, IProjectRepository projectRepository)
    {
        _profileService = profileService;
        _projectRepository = projectRepository;
    }

    // Reuses the CV checked by the profile service. Gets created projects separately through
    // IProjectRepository.
    // VG7: Återanvänd tjänstens ägarkontrollerade CV och hämta skapade projekt separat via IProjectRepository.
    public async Task<ProfileExportDto> CreateExportAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await _profileService.GetOwnProfileAsync(userId, cancellationToken);
        if (profile == null)
        {
            throw new KeyNotFoundException("Your active profile could not be found.");
        }

        // The CV is already mapped to DTOs. The model never includes the Identity account or
        // sign-in data.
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
            Experiences = profile.Experiences,
            ParticipatedProjects = profile.Projects
        };

        // XmlSerializer writes the image bytes as Base64 and keeps the content type.
        // VG7: XmlSerializer skriver bildens byte-array som Base64 och behåller den angivna innehållstypen.
        if (profile.HasProfileImage)
        {
            export.ProfileImage = await _profileService.GetImageAsync(profile.Profile.Id, userId, cancellationToken);
        }

        // Gets the projects the owner created, even if they did not choose to join them.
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

    // XmlSerializer turns the public DTO properties into XML. MemoryStream holds the bytes in
    // memory. MVC chooses the file name and handles the download.
    // VG7: XmlSerializer omvandlar DTO:ns publika egenskaper till XML. MemoryStream samlar bytes i minnet och MVC bestämmer filnamn och nedladdning.
    public byte[] Serialize(ProfileExportDto export)
    {
        var serializer = new XmlSerializer(typeof(ProfileExportDto));
        using var stream = new MemoryStream();
        serializer.Serialize(stream, export);
        return stream.ToArray();
    }
}
