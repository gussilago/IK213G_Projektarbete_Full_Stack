using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Defines CV, profile and image actions. Web sends DTOs and the Identity ID from the
// server. The service checks values and access for each record.
// Methods/Teknik: CancellationToken lets Web pass a cancellation signal to Data. The first
// profile lookup on the CV page passes RequestAborted. Calls without a token use the default.
// Business: kontrakt för CV, profilinformation och bilder. Web lämnar användar-ID från serverns autentisering och tjänsten kontrollerar åtkomst per post.
// G4b, G4c, G4d, G5, G6, G7, VG3: Web skickar Identity-ID och DTO:er; tjänsten ansvarar för validering och åtkomst.
// CancellationToken låter Web skicka en avbrottssignal vidare till Data. Det första profiluppslaget
// på CV-sidan skickar RequestAborted. Anrop utan en token använder standardvärdet.
public interface IProfileService
{
    // CurrentUserId is null for anonymous visitors. Returns the CV only if the active profile is
    // visible to the visitor.
    // G5–G7: CurrentUserId är null för anonym; returnerar bara tillgänglig aktiv profils CV.
    Task<ProfileDetailsDto?> GetDetailsAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default);

    // Gets the current user's active profile.
    // G4, G5: Hämtar aktuell användares aktiva profil.
    Task<ProfileDetailsDto?> GetOwnProfileAsync(string userId, CancellationToken cancellationToken = default);

    // Updates only the personal and visibility fields the owner can edit.
    // G4b, G6: Uppdaterar endast ägarens tillåtna person- och synlighetsfält.
    Task UpdateProfileAsync(string userId, ProfileEditDto input, CancellationToken cancellationToken = default);

    // Adds a skill to the owner's profile and checks for duplicates using the normalized name.
    // G4c: Lägger till en unik normaliserad kompetens hos ägaren.
    Task AddSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default);

    // Edits a skill that belongs to the user.
    // G4c: Ändrar en kompetens som ägs av användaren.
    Task EditSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default);

    // Removes the selected skill from the user's own profile.
    // G4c: Tar bort endast den egna profilens angivna kompetens.
    Task RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default);

    // Adds education to the user's own profile after checking the dates.
    // G4c: Lägger till egen utbildning med validerat datumintervall.
    Task AddEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default);

    // Edits an education entry owned by the user.
    // G4c: Ändrar ägarens utbildningspost.
    Task EditEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default);

    // Removes an education entry owned by the user.
    // G4c: Tar bort ägarens utbildningspost.
    Task RemoveEducationAsync(string userId, int entryId, CancellationToken cancellationToken = default);

    // Adds a work experience entry to the user's own profile.
    // G4c: Lägger till en egen erfarenhetsperiod.
    Task AddExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default);

    // Edits the owner's work experience and checks the dates.
    // G4c: Ändrar ägarens erfarenhet med giltigt datumintervall.
    Task EditExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default);

    // Removes the owner's work experience.
    // G4c: Tar bort ägarens erfarenhet.
    Task RemoveExperienceAsync(string userId, int entryId, CancellationToken cancellationToken = default);

    // Checks the image content before replacing the user's own image data.
    // G4d: Ersätter den egna bildinformationen efter validering av innehåll.
    Task UpdateImageAsync(string userId, ProfileImageDto image, CancellationToken cancellationToken = default);

    // Gets the image only if the visitor can see the CV too.
    // G5–G7: Hämtar bild endast om samma synlighetsregel som för CV tillåter det.
    Task<ProfileImageDto?> GetImageAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default);
}
