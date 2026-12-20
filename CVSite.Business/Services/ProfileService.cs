using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: ansvarar för CV och bilder, synlighet och ägarens ändringar. ProfileRepository hämtar entiteter;
// IUnitOfWork sparar spårade ändringar och DTO:er lämnar bara tillåten information till Web.
public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    public Task<ProfileDetailsDto?> GetDetailsAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default)
    {
        // TODO G5–G7: Null currentUserId betyder anonym. Annars verifieras serverns aktiva profil via GetActiveByUserIdAsync.
        // Avbryt om en autentiserad användare saknar aktiv profil; härled sedan isAuthenticated.
        // Anropa IProfileRepository.GetWithCvAsync(profileId, isAuthenticated); returnera null om profilen inte är synlig.
        // Kontrollera ägarskap separat genom Profile.UserId. Hämta HasImageAsync utan bildbytes och mappa till ProfileDetailsDto.
        throw new NotImplementedException();
    }

    public Task<ProfileDetailsDto?> GetOwnProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO G4/G5: Hämta aktiv profil via GetActiveByUserIdAsync med serverns ID och därefter GetWithCvAsync med profilens ID
        // och isAuthenticated=true. Kontrollera ägarskap, använd HasImageAsync för bildförekomst och mappa den egna profilens tillåtna CV-fält.
        throw new NotImplementedException();
    }

    public Task UpdateProfileAsync(string userId, ProfileEditDto input, CancellationToken cancellationToken = default)
    {
        // TODO G4b/G6: Hämta den egna aktiva profilen via userId. Validera namn, kontaktfält och synlighet, tilldela endast DTO:ns tillåtna fält och spara med IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task AddSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta den egna aktiva profilen och dess Skills. Trimma, normalisera, validera längd och unikhet, lägg till Skill i profilens samling och spara.
        throw new NotImplementedException();
    }

    public Task EditSkillAsync(string userId, SkillDto skill, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Kräv skill.Id > 0. Hämta ägarens aktiva profil och ladda Skills explicit; hitta kompetensen i den egna samlingen.
        // Validera nytt namn och NormalizedName mot dubbletter, tilldela fälten och spara.
        throw new NotImplementedException();
    }

    public Task RemoveSkillAsync(string userId, int skillId, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta egen aktiv profil och dess Skills, hitta angivet skillId. Ta endast bort posten som tillhör profilen och spara med IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task AddEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta egen aktiv profil och Education. Validera institution, examen och datum (slutdatum får inte föregå startdatum). Skapa posten i profilens samling och spara.
        throw new NotImplementedException();
    }

    public Task EditEducationAsync(string userId, EducationDto input, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Kräv input.Id > 0. Hämta egen aktiv profil och ladda Education explicit; hitta posten i den egna samlingen.
        // Kontrollera alla fält och datumintervall, tilldela DTO-fälten och spara.
        throw new NotImplementedException();
    }

    public Task RemoveEducationAsync(string userId, int entryId, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta egen aktiv profil med Education. Kontrollera entryId i samlingen, ta bort den egna posten och spara.
        throw new NotImplementedException();
    }

    public Task AddExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta egen aktiv profil och Experiences. Validera arbetsgivare, befattning och datumintervall; skapa Experience i samlingen och spara.
        throw new NotImplementedException();
    }

    public Task EditExperienceAsync(string userId, ExperienceDto input, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Kräv input.Id > 0. Hämta egen aktiv profil och ladda Experiences explicit, kontrollera att ID:t hör till profilen.
        // Validera fält och datum, ändra den egna posten och spara.
        throw new NotImplementedException();
    }

    public Task RemoveExperienceAsync(string userId, int entryId, CancellationToken cancellationToken = default)
    {
        // TODO G4c: Hämta egen aktiv profil med Experiences, hitta entryId som tillhör den och ta bort just den posten. Spara sedan genom IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task UpdateImageAsync(string userId, ProfileImageDto image, CancellationToken cancellationToken = default)
    {
        // TODO G4d: Hämta ägarens aktiva profil via serverns userId. Verifiera bildens faktiska filformat, läsbarhet, MIME-typ och storlek.
        // Hämta befintlig spårad bild via GetImageAsync(profile.Id); om den saknas, skapa ProfileImage och anropa AddImage.
        // Annars tilldela nya bytes och innehållstyp i den spårade entiteten. Spara sedan med IUnitOfWork.
        throw new NotImplementedException();
    }

    public Task<ProfileImageDto?> GetImageAsync(int profileId, string? currentUserId, CancellationToken cancellationToken = default)
    {
        // TODO G5–G7: Härled isAuthenticated från serverns aktiva identitet och kontrollera målprofilen via GetVisibleByIdAsync.
        // Först efter synlighetskontrollen hämtas bildentiteten med repositoryts GetImageAsync. Returnera ProfileImageDto eller null;
        // Web använder fallback när bild saknas. Läs aldrig bildbytes för en obehörig profil.
        throw new NotImplementedException();
    }
}
