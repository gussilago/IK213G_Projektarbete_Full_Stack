using System.ComponentModel.DataAnnotations;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: hanterar CV-visning, egna redigeringsformulär, profilbild och medlemskap. GET visar modellen och POST
// kontrollerar ModelState. Business ska senare ta ansvar för ägarskap, synlighet och sparande.
// Inaktiverade funktioner ger 501 vid giltig POST och 400 vid ogiltiga värden.
public class ProfileController : Controller
{
    private const string Unavailable = "Profile changes are not available yet.";
    private readonly IWebHostEnvironment _environment;

    public ProfileController(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet]
    public IActionResult Details(int? id, bool preview = false)
    {
        // TODO G5–G7/VG1: Hämta serverns currentUserId eller null för anonym, anropa IProfileService.GetDetailsAsync, returnera NotFound om CV inte får visas. Kontrollera ägarskap och anropa IProfileVisitService först efter att åtkomst godkänts.
        var model = new ProfileDetailsViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Profile details are not loaded yet."))
        {
            model.Profile = DevelopmentPreviewData.ProfileDetails(id);
        }

        return View(model);
    }

    [Authorize, HttpGet]
    public IActionResult Mine(bool preview = false)
    {
        // TODO G5/VG2/VG7: Hämta serverns userId, anropa IProfileService.GetOwnProfileAsync och IProfileVisitService.GetOwnVisitCountAsync. Fyll detaljmodellen med CanEdit och statistik endast för ägaren; saknad profil ger NotFound.
        var model = new ProfileDetailsViewModel { CanEdit = true };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Your CV data and visitor statistics are not connected yet."))
        {
            model.Profile = DevelopmentPreviewData.ProfileDetails(isOwner: true);
        }

        return View("Details", model);
    }

    [Authorize, HttpGet]
    public IActionResult Edit(bool preview = false)
    {
        // TODO G4b–G4e: Hämta egen aktiv profil via IProfileService.GetOwnProfileAsync, mappa kontaktfält och CV-listor till ProfileEditViewModel. Projektmedlemskap ändras via IProjectService.
        var model = new ProfileEditViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "CV editing is not connected. Changes cannot be saved yet."))
        {
            // Tilldelning för tilldelning visar hur en DTO blir en ViewModel.
            // När tjänsten ansluts hämtas samma fält från den godkända egna profilen.
            var profile = DevelopmentPreviewData.ProfileDetails(isOwner: true);
            model.ProfileId = profile.Profile.Id;
            model.FirstName = profile.Profile.FirstName;
            model.LastName = profile.Profile.LastName;
            model.Address = profile.Address;
            model.ContactEmail = profile.ContactEmail;
            model.IsPrivate = profile.Profile.IsPrivate;
            model.Skills = profile.Skills;
            model.Education = profile.Education;
            model.Experiences = profile.Experiences;
            model.Projects = profile.Projects;
        }
        return View(model);
    }

    [Authorize, HttpPost]
    public IActionResult Edit(ProfileEditViewModel input)
    {
        // TODO G4b/G6: Validera ModelState; fyll om visningslistor vid fel. Hämta serverns userId, mappa till ProfileEditDto och anropa IProfileService.UpdateProfileAsync. Hantera saknad/obehörig profil och redirecta till Mine vid framgång.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpGet]
    public IActionResult AddSkill(bool preview = false)
    {
        // G4c: GET visar en tom SkillInputModel och återanvänder SkillEditor. POST ska senare spara via IProfileService.
        DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable);
        ViewData["Title"] = "Add skill";
        ViewData["FormAction"] = nameof(AddSkill);
        return View("SkillEditor", new SkillInputModel());
    }

    [Authorize, HttpGet]
    public IActionResult EditSkill(int? id, bool preview = false)
    {
        // TODO G4c: Kräv angivet id > 0 för verklig redigering. Hämta den egna aktiva profilen genom IProfileService och leta upp kompetensen.
        // Visa befintliga fält i SkillEditor eller avvisa saknad/obehörig post.
        ViewData["Title"] = "Edit skill";
        ViewData["FormAction"] = nameof(EditSkill);
        var model = new SkillInputModel { Id = id };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable))
        {
            var skill = DevelopmentPreviewData.ProfileDetails().Skills.FirstOrDefault(item => item.Id == id);
            model.Name = skill?.Name ?? string.Empty;
        }
        return View("SkillEditor", model);
    }

    [Authorize, HttpPost]
    public IActionResult AddSkill(SkillInputModel input)
    {
        // TODO G4c: Validera formuläret, hämta serverns användar-ID, mappa till SkillDto, anropa IProfileService.AddSkillAsync. Tjänsten kontrollerar normalisering och dubbletter, redirecta till Edit efter sparande.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult EditSkill(SkillInputModel input)
    {
        // TODO G4c: Kräv input.Id.HasValue och input.Id.Value > 0, validera namn, hämta serverns userId och anropa IProfileService.EditSkillAsync med SkillDto.
        // Ägar- och dubblettkontroll sker i Business. Vid framgång redirect till Edit.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult RemoveSkill([Range(1, int.MaxValue)] int id)
    {
        // TODO G4c: Validera ID, hämta autentiserat userId och anropa IProfileService.RemoveSkillAsync. Tjänsten tar endast bort ägarens kompetens. Redirecta till Edit efter lyckat sparande.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpGet]
    public IActionResult AddEducation(bool preview = false)
    {
        // G4c: GET visar tom utbildningseditor. FormAction anger vilken POST som används när funktionen implementerats.
        DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable);
        ViewData["Title"] = "Add education";
        ViewData["FormAction"] = nameof(AddEducation);
        return View("EducationEditor", new EducationInputModel());
    }

    [Authorize, HttpGet]
    public IActionResult EditEducation(int? id, bool preview = false)
    {
        // TODO G4c: Kräv angivet id > 0 för verklig redigering. Hämta egen profil och rätt utbildning via IProfileService.
        // Fyll utbildningsmodellens fält inklusive datum; saknad eller obehörig post ska avvisas.
        ViewData["Title"] = "Edit education";
        ViewData["FormAction"] = nameof(EditEducation);
        var model = new EducationInputModel { Id = id };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable))
        {
            var item = DevelopmentPreviewData.ProfileDetails().Education.FirstOrDefault(entry => entry.Id == id);
            if (item != null)
            {
                model.Institution = item.Institution;
                model.Qualification = item.Qualification;
                model.Description = item.Description;
                model.StartDate = item.StartDate;
                model.EndDate = item.EndDate;
            }
        }
        return View("EducationEditor", model);
    }

    [Authorize, HttpPost]
    public IActionResult AddEducation(EducationInputModel input)
    {
        // TODO G4c: Kontrollera ModelState inklusive datumintervall, hämta serverns userId, mappa EducationDto och anropa IProfileService.AddEducationAsync. Redirecta till Edit när sparandet lyckas.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult EditEducation(EducationInputModel input)
    {
        // TODO G4c: Kräv input.Id.HasValue och input.Id.Value > 0 samt validera fält och datum.
        // Anropa IProfileService.EditEducationAsync med serverns userId och DTO. Hantera åtkomst- eller valideringsfel och redirecta till Edit vid framgång.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult RemoveEducation([Range(1, int.MaxValue)] int id)
    {
        // TODO G4c: Validera ID, hämta eget userId och anropa IProfileService.RemoveEducationAsync. Tjänsten kontrollerar att posten hör till ägaren och sparar före redirect.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpGet]
    public IActionResult AddExperience(bool preview = false)
    {
        // G4c: GET återanvänder ExperienceEditor med en tom modell för en ny CV-post.
        DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable);
        ViewData["Title"] = "Add experience";
        ViewData["FormAction"] = nameof(AddExperience);
        return View("ExperienceEditor", new ExperienceInputModel());
    }

    [Authorize, HttpGet]
    public IActionResult EditExperience(int? id, bool preview = false)
    {
        // TODO G4c: Kräv angivet id > 0 för verklig redigering. Hämta egen aktiv profil och erfarenhet via IProfileService.
        // Fyll ExperienceInputModel endast med ägarens valda post. Avvisa obehörigt eller saknat ID.
        ViewData["Title"] = "Edit experience";
        ViewData["FormAction"] = nameof(EditExperience);
        var model = new ExperienceInputModel { Id = id };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable))
        {
            var item = DevelopmentPreviewData.ProfileDetails().Experiences.FirstOrDefault(entry => entry.Id == id);
            if (item != null)
            {
                model.Employer = item.Employer;
                model.Position = item.Position;
                model.Description = item.Description;
                model.StartDate = item.StartDate;
                model.EndDate = item.EndDate;
            }
        }
        return View("ExperienceEditor", model);
    }

    [Authorize, HttpPost]
    public IActionResult AddExperience(ExperienceInputModel input)
    {
        // TODO G4c: Validera ModelState inklusive datum, mappa ExperienceDto och anropa IProfileService.AddExperienceAsync med serverns userId. Redirecta till Edit efter sparande.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult EditExperience(ExperienceInputModel input)
    {
        // TODO G4c: Kräv input.Id.HasValue och input.Id.Value > 0 samt validera fält och datum.
        // Anropa IProfileService.EditExperienceAsync med serverns userId. Tjänsten kontrollerar ägaren, sparar och Web redirectar till Edit.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpPost]
    public IActionResult RemoveExperience([Range(1, int.MaxValue)] int id)
    {
        // TODO G4c: Validera ID och hämta serverns userId. Anropa IProfileService.RemoveExperienceAsync och hantera saknad/obehörig post före redirect till Edit.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [Authorize, HttpGet]
    public IActionResult EditImage(bool preview = false)
    {
        // TODO G4d: Hämta egen aktiv profil och bildförekomst med IProfileService. Fyll ProfileImageInputModel:s visningsfält på servern, så vyn kan visa befintlig bild eller fallback.
        DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Image upload is not available yet.");
        return View(new ProfileImageInputModel());
    }

    [Authorize, HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public IActionResult EditImage(ProfileImageInputModel input)
    {
        // TODO G4d: Validera ModelState, läs enbart godkänd filstorlek och anropa IProfileService.UpdateImageAsync med serverns userId och ProfileImageDto. Business måste verifiera faktiskt bildformat och ägarskap innan lagring. Redirecta till Edit efter sparande.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }

    [HttpGet]
    public IActionResult Image(int id)
    {
        // TODO G5–G7: Hämta currentUserId från servern, anropa IProfileService.GetImageAsync som kontrollerar synlighet. Returnera File med godkänd MIME-typ eller NotFound, aldrig privata bildbytes till obehörig.
        return StatusCode(StatusCodes.Status501NotImplemented, "Profile images are not available yet.");
    }

    [Authorize, HttpGet]
    public IActionResult Memberships(bool preview = false)
    {
        // TODO G4e: Hämta alla projekt via IProjectService och erhåll den egna aktiva profilens medlemskap från Business. Fyll AvailableProjects och SelectedProjectIds till checkbox-listan.
        var model = new ProjectMembershipViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Project memberships are not connected yet."))
        {
            model.AvailableProjects = DevelopmentPreviewData.Projects();
            model.SelectedProjectIds.Add(1);
        }
        return View(model);
    }

    [Authorize, HttpPost]
    public IActionResult Memberships(ProjectMembershipViewModel input)
    {
        // TODO G4e: Validera positiva valda projekt-ID:n, hämta serverns userId och anropa IProjectService.UpdateMembershipsAsync. Tjänsten kontrollerar projekt och ägare, sparar och Web redirectar till Edit.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }
}
