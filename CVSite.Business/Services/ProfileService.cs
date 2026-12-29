using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: Handles CVs, profile details and pictures. The service checks who can read and change
// them.
// Methods/Teknik: Repository, Unit of Work and DTO. Lazy Loading gets each CV part when we use it
// while the same DbContext is active. We use async/await for database calls and pass on the
// CancellationToken if the request is cancelled.
// Business: Här hanterar vi CV, profiluppgifter och bilder. Tjänsten kontrollerar vem som får läsa och ändra dem.
// Teknik: Repository, Unit of Work och DTO. Lazy loading hämtar CV-delarna när vi använder dem medan samma DbContext är aktiv.
// Vi använder async/await för databasanropen och skickar vidare CancellationToken om begäran avbryts.
// G4b, G4c, G4d, G5, G6, G7, VG3: Profiluppgifter, CV, bild och synlighet.
public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    // For CV viewing, the service checks that the visitor's account is active and passes the
    // visibility rule to the repository.
    // G5, G6, G7, VG3: CV-visning. Tjänsten kontrollerar besökarens aktiva konto och skickar synlighetsregeln till repositoryt.
    public async Task<ProfileDetailsDto?> GetDetailsAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default)
    {
        // A signed-in visitor still needs an active profile. CVs and images use the same SQL
        // filter.
        // En inloggad besökare måste fortfarande ha en aktiv profil. Samma SQL-filter används för CV och bilder.
        Profile? visitor = null;
        if (currentUserId != null)
        {
            visitor = await _profileRepository.GetActiveByUserIdAsync(currentUserId, cancellationToken);
            if (visitor == null)
            {
                return null;
            }
        }

        var profile = await _profileRepository.GetWithCvAsync(profileId, currentUserId != null, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        // The DTO only has the contact and CV details Web should show. We map the entities before
        // sending the details to Web.
        // G5: DTO:n samlar enbart de kontaktfält och CV-uppgifter som Web ska visa. Entiteterna mappas till DTO:er innan uppgifterna lämnas till Web.
        var details = new ProfileDetailsDto
        {
            Profile = new ProfileSummaryDto
            {
                Id = profile.Id,
                FirstName = profile.FirstName,
                LastName = profile.LastName,
                IsPrivate = profile.IsPrivate,
                ImageData = profile.ProfileImage?.ImageData ?? Array.Empty<byte>()
            },
            Address = profile.Address,
            ContactEmail = profile.ContactEmail,
            PhoneNumber = profile.PhoneNumber,
            HasProfileImage = await _profileRepository.HasImageAsync(profile.Id, cancellationToken),
            IsOwner = profile.UserId == currentUserId
        };
        // We already have the visitor's profile, so we can show the sender's name without another
        // query.
        // G11: Vi har redan hämtat besökarens profil, så vi kan visa avsändarnamnet utan en extra fråga.
        if (visitor != null)
        {
            details.MessageSenderName = $"{visitor.FirstName} {visitor.LastName}";
        }

        // Lazy Loading gets Profile.Skills, Education and Experiences when we use each list.
        // Business maps the entities to DTOs while DbContext is active, so the view does not have
        // to load them.
        // G5: Profile.Skills, Education och Experiences hämtas automatiskt när respektive samling används.
        // Business mappar entiteterna till DTO:er medan DbContext är aktiv, så vyn behöver inte utlösa lazy loading.
        foreach (var skill in profile.Skills.OrderBy(skill => skill.Name))
        {
            details.Skills.Add(new SkillDto { Id = skill.Id, Name = skill.Name });
        }
        foreach (var education in profile.Education.OrderByDescending(entry => entry.StartDate))
        {
            details.Education.Add(new EducationDto
            {
                Id = education.Id,
                Institution = education.Institution,
                Qualification = education.Qualification,
                Description = education.Description,
                StartDate = education.StartDate,
                EndDate = education.EndDate
            });
        }
        foreach (var experience in profile.Experiences.OrderByDescending(entry => entry.StartDate))
        {
            details.Experiences.Add(new ExperienceDto
            {
                Id = experience.Id,
                Employer = experience.Employer,
                Position = experience.Position,
                Description = experience.Description,
                StartDate = experience.StartDate,
                EndDate = experience.EndDate
            });
        }
        // Lazy Loading gets memberships and then each Project as we use the links.
        // G5, G7: Lazy loading hämtar medlemskapen och sedan respektive Project när vi använder navigationen.
        foreach (var membership in profile.ProjectMemberships)
        {
            var project = membership.Project;
            details.Projects.Add(new ProjectSummaryDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                CreatedAtUtc = project.CreatedAtUtc
            });
        }

        return details;
    }

    // Use the Identity ID to find the active profile and reuse the details method to get the same
    // CV data.
    // G4b, G4c, G4d, G5, VG7: Utgå från Identity-ID, hitta den aktiva profilen och återanvänd detaljtjänsten för samma CV-data.
    public async Task<ProfileDetailsDto?> GetOwnProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        var profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        var details = await GetDetailsAsync(profile.Id, userId, cancellationToken);
        if (details == null || !details.IsOwner)
        {
            return null;
        }
        return details;
    }

    // Check ownership first. Check the allowed contact fields and update profile visibility.
    // Business checks again because callers outside MVC do not go through its Data Annotations.
    // G4b, G6: Verifiera ägarskap först, validera tillåtna kontaktfält och ändra profilens privata/offentliga status.
    // Business validerar igen eftersom tjänsten även kan anropas utanför MVC och dess Data Annotations.
    public async Task UpdateProfileAsync(string userId, ProfileEditDto input, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var firstName = RequiredText(input.FirstName, 100, "First name");
        var lastName = RequiredText(input.LastName, 100, "Last name");
        var address = OptionalText(input.Address, 300, "Address");
        var email = OptionalText(input.ContactEmail, 254, "Contact email");
        var phone = OptionalText(input.PhoneNumber, 50, "Phone number");
        if (email != null && !new EmailAddressAttribute().IsValid(email))
        {
            throw new ValidationException("Enter a valid contact email address.");
        }
        if (phone != null && !new PhoneAttribute().IsValid(phone))
        {
            throw new ValidationException("Enter a valid phone number.");
        }

        // Only allowed profile fields change. Account sign-in data stays the same.
        // Endast tillåtna profilfält ändras; kontots inloggningsuppgifter påverkas inte.
        profile.FirstName = firstName;
        profile.LastName = lastName;
        profile.Address = address;
        profile.ContactEmail = email;
        profile.PhoneNumber = phone;
        profile.IsPrivate = input.IsPrivate;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Add a skill to the owner's Skills list. Uppercase NormalizedName keeps duplicate checks and
    // skill searches consistent.
    // G4c, VG6: Lägg till en kompetens i ägarens Skills-samling. Stora bokstäver i NormalizedName gör dubblettkontroll och kompetenssökning konsekvent.
    public async Task AddSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var name = RequiredText(skill.Name, 100, "Skill name");
        var normalizedName = RequiredText(name.ToUpperInvariant(), 100, "Skill name");
        CheckDuplicateSkill(profile, normalizedName, 0);
        profile.Skills.Add(new Skill { Name = name, NormalizedName = normalizedName });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Find the entry ID in the owner's own list. Leave that entry out of the duplicate check when
    // renaming it.
    // G4c: Sök post-ID i den egna samlingen. Vid namnändring undantas den aktuella posten från dubblettkontrollen.
    public async Task EditSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var existing = profile.Skills.FirstOrDefault(entry => entry.Id == skill.Id);
        if (existing == null)
        {
            throw new KeyNotFoundException("The skill could not be found.");
        }
        var name = RequiredText(skill.Name, 100, "Skill name");
        var normalizedName = RequiredText(name.ToUpperInvariant(), 100, "Skill name");
        CheckDuplicateSkill(profile, normalizedName, existing.Id);
        existing.Name = name;
        existing.NormalizedName = normalizedName;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Find the owner's skill and remove the link. EF saves the deletion through Unit of Work.
    // G4c: Hitta enbart ägarens kompetens och ta bort relationen. EF sparar borttagningen av den ägda CV-posten via Unit of Work.
    public async Task RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var skill = profile.Skills.FirstOrDefault(entry => entry.Id == skillId);
        if (skill == null)
        {
            throw new KeyNotFoundException("The skill could not be found.");
        }
        profile.Skills.Remove(skill);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Create the education entry with valid values and dates. EF sets ProfileId from the link to
    // the owner's list.
    // G4c: Skapa utbildningspost med giltiga värden och datum. EF fyller ProfileId genom kopplingen till ägarens samling.
    public async Task AddEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var education = new Education();
        SetEducationFields(education, input);
        profile.Education.Add(education);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Find the owner's education entry and reuse the same field and date checks as when adding
    // one.
    // G4c: Hitta den ägda utbildningsposten och återanvänd samma fält- och datumvalidering som vid tillägg.
    public async Task EditEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var education = profile.Education.FirstOrDefault(entry => entry.Id == input.Id);
        if (education == null)
        {
            throw new KeyNotFoundException("The education entry could not be found.");
        }
        SetEducationFields(education, input);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Check that the education ID is in the user's own CV list before EF marks it for deletion.
    // G4c: Utbildningens ID jämförs med den egna CV-listan innan EF markerar posten för borttagning.
    public async Task RemoveEducationAsync(string userId, int entryId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var education = profile.Education.FirstOrDefault(entry => entry.Id == entryId);
        if (education == null)
        {
            throw new KeyNotFoundException("The education entry could not be found.");
        }
        profile.Education.Remove(education);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Add work experience to the owner's Experiences list. EF sets its foreign key from the
    // relationship.
    // G4c: Erfarenheten läggs till i ägarens Experiences-samling och får sin främmande nyckel via EF-relationen.
    public async Task AddExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var experience = new Experience();
        SetExperienceFields(experience, input);
        profile.Experiences.Add(experience);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Reuse the field and date checks for a work experience entry owned by the user.
    // G4c: Återanvänd fält- och datumvalidering för en befintlig erfarenhet som tillhör ägaren.
    public async Task EditExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var experience = profile.Experiences.FirstOrDefault(entry => entry.Id == input.Id);
        if (experience == null)
        {
            throw new KeyNotFoundException("The experience entry could not be found.");
        }
        SetExperienceFields(experience, input);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Remove the owner's work experience entry. An ID owned by someone else causes
    // KeyNotFoundException and nothing is saved.
    // G4c: Ta bort en egen erfarenhetsperiod. Ett främmande ID ger KeyNotFoundException och sparandet uteblir.
    public async Task RemoveExperienceAsync(string userId, int entryId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        var experience = profile.Experiences.FirstOrDefault(entry => entry.Id == entryId);
        if (experience == null)
        {
            throw new KeyNotFoundException("The experience entry could not be found.");
        }
        profile.Experiences.Remove(experience);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Check the owner and let SkiaSharp check the real format and read the file before saving.
    // ProfileId is the unique key, so the picture can be added or replaced.
    // G4d: Kontrollera ägare och låt SkiaSharp validera filens faktiska format och läsbarhet före databasändring. ProfileId är bildens unika nyckel, därför kan en bild skapas eller ersättas.
    public async Task UpdateImageAsync(string userId, ProfileImageDto image, CancellationToken cancellationToken = default)
    {
        var profile = await GetOwnedProfileAsync(userId, cancellationToken);
        ProfileImageValidator.Validate(image);
        var existing = await _profileRepository.GetImageAsync(profile.Id, cancellationToken);
        if (existing == null)
        {
            existing = new ProfileImage { ProfileId = profile.Id };
            _profileRepository.AddImage(existing);
        }
        existing.ImageData = image.ImageData;
        existing.ContentType = image.ContentType.ToLowerInvariant();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // Get the image bytes only when the visitor passes the same visibility check as for the CV.
    // G4d, G5, G6, G7, VG3: Bildens byte-array hämtas först när samma synlighetsregel som för CV-sidan godkänt besökaren.
    public async Task<ProfileImageDto?> GetImageAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default)
    {
        if (currentUserId != null)
        {
            var visitor = await _profileRepository.GetActiveByUserIdAsync(currentUserId, cancellationToken);
            if (visitor == null)
            {
                return null;
            }
        }
        var profile = await _profileRepository.GetVisibleByIdAsync(profileId, currentUserId != null, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        // Get the image bytes after checking visibility.
        // Först efter synlighetskontrollen hämtas bildens bytes.
        var image = await _profileRepository.GetImageAsync(profile.Id, cancellationToken);
        if (image == null)
        {
            return null;
        }
        return new ProfileImageDto { ImageData = image.ImageData, ContentType = image.ContentType };
    }

    // Get the owner's active profile by Identity ID. If it is missing, stop before saving. Lazy
    // Loading gets the CV list we use from that profile, so entries from other profiles cannot be
    // selected.
    // G4b, G4c, G4d, VG3: Hämta ägarens aktiva profil via Identity-ID. Saknad profil ger fel innan en ändring kan sparas.
    // Lazy loading hämtar just den egna CV-samling som används, så ingen annan profils poster kan väljas.
    private async Task<Profile> GetOwnedProfileAsync(string userId, CancellationToken cancellationToken)
    {
        // Always get the owner from the server. A profile ID from the form does not identify the
        // owner.
        // Använd aldrig ett profil-ID från ett formulär när ägaren ska identifieras.
        var profile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (profile == null)
        {
            throw new KeyNotFoundException("Your active profile could not be found.");
        }
        return profile;
    }

    // A normalized skill name can only appear once per profile. On edit, excludedId stops the
    // entry from being checked against itself.
    // G4c, VG6: Samma normaliserade namn tillåts endast en gång per profil. Vid redigering behövs excludedId för att posten inte ska jämföras med sig själv.
    private static void CheckDuplicateSkill(Profile profile, string normalizedName, int excludedId)
    {
        if (profile.Skills.Any(skill => skill.Id != excludedId && skill.NormalizedName == normalizedName))
        {
            throw new ValidationException("This skill already exists in your CV.");
        }
    }

    // Check all education fields before setting them on the tracked entity. This keeps invalid
    // values from being saved.
    // G4c: Validera alla utbildningsfält före tilldelning till den spårade entiteten, så att felaktiga värden inte börjar sparas.
    private static void SetEducationFields(Education education, EducationDto input)
    {
        var institution = RequiredText(input.Institution, 200, "Institution");
        var qualification = RequiredText(input.Qualification, 200, "Qualification");
        var description = OptionalText(input.Description, 2000, "Description");
        ValidateDates(input.StartDate, input.EndDate);
        education.Institution = institution;
        education.Qualification = qualification;
        education.Description = description;
        education.StartDate = input.StartDate?.Date;
        education.EndDate = input.EndDate?.Date;
    }

    // Check and trim experience fields before assigning them. Date keeps the calendar date without
    // the time.
    // G4c: Erfarenhetsfält valideras och trimmas före tilldelning. Date sparar kalenderdagen utan onödig tidsdel.
    private static void SetExperienceFields(Experience experience, ExperienceDto input)
    {
        var employer = RequiredText(input.Employer, 200, "Employer");
        var position = RequiredText(input.Position, 200, "Position");
        var description = OptionalText(input.Description, 2000, "Description");
        ValidateDates(input.StartDate, input.EndDate);
        experience.Employer = employer;
        experience.Position = position;
        experience.Description = description;
        experience.StartDate = input.StartDate?.Date;
        experience.EndDate = input.EndDate?.Date;
    }

    // Business checks data from clients outside MVC too. After trimming, required text needs at
    // least one character and must fit the database field.
    // Business validerar även data från andra klienter än MVC-formulären.
    // G4b, G4c: Obligatorisk text ska efter trimning innehålla minst ett tecken och rymmas i databasfältet.
    private static string RequiredText(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
        {
            throw new ValidationException($"{fieldName} must contain 1 to {maxLength} characters.");
        }
        return value.Trim();
    }

    // Save empty optional text as null. Entered text must fit the same limit as the entity field.
    // G4b, G4c: Valfri tom text sparas som null. Inmatade värden måste hålla samma maxlängd som entiteten.
    private static string? OptionalText(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        if (value.Trim().Length > maxLength)
        {
            throw new ValidationException($"{fieldName} cannot exceed {maxLength} characters.");
        }
        return value.Trim();
    }

    // When both dates are set, the end date must be on or after the start date. Use null for open
    // or undated entries.
    // G4c: Slutdatum måste vara lika med eller senare än startdatum när båda finns. Null används för öppna/odaterade poster.
    private static void ValidateDates(DateTime? startDate, DateTime? endDate)
    {
        if (startDate.HasValue && endDate.HasValue && endDate.Value.Date < startDate.Value.Date)
        {
            throw new ValidationException("The end date cannot be before the start date.");
        }
    }
}
