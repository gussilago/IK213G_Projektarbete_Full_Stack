using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: kontrakt för CV, profilinformation och bilder. Web lämnar användar-ID från serverns autentisering och tjänsten kontrollerar åtkomst per post.
// KRAV G4b G4c G4d G5 G6 G7 VG3 – Web skickar Identity-ID och DTO:er; tjänsten ansvarar för validering och åtkomst.
// TEKNIK CancellationToken – valfri parameter som kan skickas vidare från Web till Data. Profil-actions använder för närvarande standardvärdet, medan RegisterModel uttryckligen skickar RequestAborted.
public interface IProfileService
{
    // G5–G7: currentUserId är null för anonym; returnerar bara tillgänglig aktiv profils CV.
    Task<ProfileDetailsDto?> GetDetailsAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default);

    // G4/G5: hämtar aktuell användares aktiva profil.
    Task<ProfileDetailsDto?> GetOwnProfileAsync(string userId, CancellationToken cancellationToken = default);

    // G4b/G6: uppdaterar endast ägarens tillåtna person- och synlighetsfält.
    Task UpdateProfileAsync(string userId, ProfileEditDto input, CancellationToken cancellationToken = default);

    // G4c: lägger till en unik normaliserad kompetens hos ägaren.
    Task AddSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default);

    // G4c: ändrar en kompetens som ägs av användaren.
    Task EditSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default);

    // G4c: tar bort endast den egna profilens angivna kompetens.
    Task RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default);

    // G4c: lägger till egen utbildning med validerat datumintervall.
    Task AddEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default);

    // G4c: ändrar ägarens utbildningspost.
    Task EditEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default);

    // G4c: tar bort ägarens utbildningspost.
    Task RemoveEducationAsync(string userId, int entryId, CancellationToken cancellationToken = default);

    // G4c: lägger till en egen erfarenhetsperiod.
    Task AddExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default);

    // G4c: ändrar ägarens erfarenhet med giltigt datumintervall.
    Task EditExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default);

    // G4c: tar bort ägarens erfarenhet.
    Task RemoveExperienceAsync(string userId, int entryId, CancellationToken cancellationToken = default);

    // G4d: ersätter den egna bildinformationen efter validering av innehåll.
    Task UpdateImageAsync(string userId, ProfileImageDto image, CancellationToken cancellationToken = default);

    // G5–G7: hämtar bild endast om samma synlighetsregel som för CV tillåter det.
    Task<ProfileImageDto?> GetImageAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default);
}
