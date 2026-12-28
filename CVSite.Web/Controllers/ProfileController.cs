using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Web.ViewModels.Messages;
using CVSite.Web.ViewModels.Profile;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace CVSite.Web.Controllers;

// Web: tar emot CV-anrop och formulär. Identity fastställer besökaren; Business kontrollerar åtkomst och sparar.
// KRAV G4b G4c G4d G5 G6 G7 VG1 VG2 VG7 – profil, CV, bild, synlighet, besök och exportlänk.
// TEKNIK async/await – SQL-anrop och filkopiering innebär väntan på I/O. await låter MVC använda trådar till andra begäranden under väntan.
// TEKNIK MVC – GET visar data/formulär, POST kontrollerar ModelState och Identity. RedirectToAction efter sparande förhindrar att omladdning skickar formuläret igen.
public class ProfileController : Controller
{
    private const string Unavailable = "Profile changes are not available yet.";
    private const string VisitorCookie = "CVSite.Visitor";
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IProfileService _profileService;
    private readonly IProjectService _projectService;
    private readonly IProfileVisitService _visitService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager,
        IProfileService profileService, IProjectService projectService, IProfileVisitService visitService, ILogger<ProfileController> logger)
    {
        _environment = environment;
        _userManager = userManager;
        _profileService = profileService;
        _projectService = projectService;
        _visitService = visitService;
        _logger = logger;
    }

    // KRAV G5 G6 G7 VG1 VG2 – CV-visning. Saknade eller otillåtna profiler ger 404 innan besök registreras.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Details(int? id)
    {
        if (!id.HasValue || id.Value <= 0)
        {
            return NotFound();
        }

        var userId = _userManager.GetUserId(User);
        var profile = await _profileService.GetDetailsAsync(id.Value, userId, HttpContext.RequestAborted);
        if (profile == null)
        {
            return NotFound();
        }

        // KRAV VG2 – ägarkontrollen i Business avgör om besöksantal får hämtas och visas.
        var model = new ProfileDetailsViewModel { Profile = profile, CanEdit = profile.IsOwner };
        if (profile.IsOwner)
        {
            model.VisitorCount = await _visitService.GetOwnVisitCountAsync(userId!);
        }
        else
        {
            // KRAV G11 – formuläret får mottagarens ID och den aktiva besökarens namn från samma godkända CV-modell.
            model.MessageForm = new SendMessageInputModel
            {
                RecipientProfileId = profile.Profile.Id,
                SenderName = profile.MessageSenderName
            };

            // Registrera bara besök efter att tjänsten har godkänt profilens synlighet.
            string? anonymousId = null;
            if (userId == null)
            {
                anonymousId = GetAnonymousVisitorId();
            }
            await _visitService.RecordVisitAsync(id.Value, userId, anonymousId);
        }

        return View(model);
    }

    // KRAV G5 VG2 VG7 – den inloggades egen CV-sida med besöksantal och möjlighet till export.
    // Identity-ID hämtas ur sessionen. En routeparameter ska inte kunna välja vilken profil som är 'min'.
    [Authorize, HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Mine()
    {
        var userId = _userManager.GetUserId(User)!;
        var profile = await _profileService.GetOwnProfileAsync(userId);
        if (profile == null)
        {
            return NotFound();
        }
        return View("Details", new ProfileDetailsViewModel
        {
            Profile = profile,
            CanEdit = true,
            VisitorCount = await _visitService.GetOwnVisitCountAsync(userId)
        });
    }

    // KRAV G4b G4c G4d G6 – GET hämtar egna kontaktfält, CV-listor, bildförekomst och synlighetsval.
    [Authorize, HttpGet]
    public async Task<IActionResult> Edit()
    {
        var profile = await GetOwnProfileAsync();
        if (profile == null)
        {
            return NotFound();
        }

        var model = new ProfileEditViewModel
        {
            FirstName = profile.Profile.FirstName,
            LastName = profile.Profile.LastName,
            Address = profile.Address,
            ContactEmail = profile.ContactEmail,
            PhoneNumber = profile.PhoneNumber,
            IsPrivate = profile.Profile.IsPrivate
        };
        PopulateProfileEdit(model, profile);
        return View(model);
    }

    // KRAV G4b G6 – POST tar emot tillåtna profilfält, kontrollerar Data Annotations via ModelState och sparar genom Business.
    [Authorize, HttpPost]
    public async Task<IActionResult> Edit(ProfileEditViewModel input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Ägaren hämtas från Identity. DTO:n innehåller bara redigerbara fält, så främmande profil-ID eller Identity-uppgifter kan inte skrivas över.
                await _profileService.UpdateProfileAsync(_userManager.GetUserId(User)!, new ProfileEditDto
                {
                    FirstName = input.FirstName,
                    LastName = input.LastName,
                    Address = input.Address,
                    ContactEmail = input.ContactEmail,
                    PhoneNumber = input.PhoneNumber,
                    IsPrivate = input.IsPrivate
                });
                TempData["OperationStatus"] = "Success: Your profile has been updated.";
                return RedirectToAction(nameof(Mine));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ValidationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }
            catch (DbUpdateException exception)
            {
                AddSaveError(exception);
            }
        }

        // När valideringen misslyckas måste visningslistorna fyllas på nytt från servern.
        var profile = await GetOwnProfileAsync();
        if (profile == null)
        {
            return NotFound();
        }
        PopulateProfileEdit(input, profile);
        return View(input);
    }

    // KRAV G4c – kompetens. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddSkill()
    {
        SetEditor("Add skill", nameof(AddSkill));
        return View("SkillEditor", new SkillInputModel());
    }

    // KRAV G4c – kompetens. GET letar endast i den egna kompetenslistan och fyller formuläret med postens befintliga värden.
    [Authorize, HttpGet]
    public async Task<IActionResult> EditSkill(int? id)
    {
        var profile = await GetOwnProfileAsync();
        var entry = profile?.Skills.FirstOrDefault(item => item.Id == id);
        if (entry == null)
        {
            return NotFound();
        }
        SetEditor("Edit skill", nameof(EditSkill));
        return View("SkillEditor", new SkillInputModel
        {
            Id = entry.Id,
            Name = entry.Name
        });
    }

    // KRAV G4c – kompetens. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddSkill(SkillInputModel input)
    {
        SetEditor("Add skill", nameof(AddSkill));
        return await SaveSkillAsync(input, false);
    }

    // KRAV G4c – kompetens. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditSkill(SkillInputModel input)
    {
        SetEditor("Edit skill", nameof(EditSkill));
        return await SaveSkillAsync(input, true);
    }

    // Tillägg och redigering delar formulär, validering och felhantering.
    // KRAV G4c – kompetens. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
    // ValidationException visas som formulärfel. Saknad/obehörig post ger 404 och databasfel loggas via AddSaveError.
    private async Task<IActionResult> SaveSkillAsync(SkillInputModel input, bool isEdit)
    {
        if (isEdit && (!input.Id.HasValue || input.Id.Value <= 0))
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("SkillEditor", input);
        }

        var entry = new SkillDto
        {
            Name = input.Name
        };

        // Identity anger ägaren. Business kontrollerar att en post som redigeras tillhör denna profil.
        var userId = _userManager.GetUserId(User)!;
        try
        {
            if (isEdit)
            {
                entry.Id = input.Id.GetValueOrDefault();
                await _profileService.EditSkillAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The skill has been updated.";
            }
            else
            {
                await _profileService.AddSkillAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The skill has been added.";
            }
            return RedirectToAction(nameof(Edit));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException exception)
        {
            AddSaveError(exception);
        }

        return View("SkillEditor", input);
    }

    // KRAV G4c – kompetens. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
    [Authorize, HttpPost]
    public async Task<IActionResult> RemoveSkill([Range(1, int.MaxValue)] int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        try
        {
            await _profileService.RemoveSkillAsync(_userManager.GetUserId(User)!, id);
            TempData["OperationStatus"] = "Success: The skill has been removed.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not remove a CV entry.");
            TempData["OperationStatus"] = "Error: The entry could not be removed. Please try again.";
        }
        return RedirectToAction(nameof(Edit));
    }

    // KRAV G4c – utbildning. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddEducation()
    {
        SetEditor("Add education", nameof(AddEducation));
        return View("EducationEditor", new EducationInputModel());
    }

    // KRAV G4c – utbildning. GET letar endast i den egna utbildningslistan och fyller formuläret med postens befintliga värden.
    [Authorize, HttpGet]
    public async Task<IActionResult> EditEducation(int? id)
    {
        var profile = await GetOwnProfileAsync();
        var entry = profile?.Education.FirstOrDefault(item => item.Id == id);
        if (entry == null)
        {
            return NotFound();
        }
        SetEditor("Edit education", nameof(EditEducation));
        return View("EducationEditor", new EducationInputModel
        {
            Id = entry.Id,
            Institution = entry.Institution,
            Qualification = entry.Qualification,
            Description = entry.Description,
            StartDate = entry.StartDate,
            EndDate = entry.EndDate
        });
    }

    // KRAV G4c – utbildning. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddEducation(EducationInputModel input)
    {
        SetEditor("Add education", nameof(AddEducation));
        return await SaveEducationAsync(input, false);
    }

    // KRAV G4c – utbildning. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditEducation(EducationInputModel input)
    {
        SetEditor("Edit education", nameof(EditEducation));
        return await SaveEducationAsync(input, true);
    }

    // Tillägg och redigering delar formulär, validering och felhantering.
    // KRAV G4c – utbildning. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
    // ValidationException visas som formulärfel. Saknad/obehörig post ger 404 och databasfel loggas via AddSaveError.
    private async Task<IActionResult> SaveEducationAsync(EducationInputModel input, bool isEdit)
    {
        if (isEdit && (!input.Id.HasValue || input.Id.Value <= 0))
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("EducationEditor", input);
        }

        var entry = new EducationDto
        {
            Institution = input.Institution,
            Qualification = input.Qualification,
            Description = input.Description,
            StartDate = input.StartDate,
            EndDate = input.EndDate
        };

        // Identity anger ägaren. Business kontrollerar att en post som redigeras tillhör denna profil.
        var userId = _userManager.GetUserId(User)!;
        try
        {
            if (isEdit)
            {
                entry.Id = input.Id.GetValueOrDefault();
                await _profileService.EditEducationAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The education has been updated.";
            }
            else
            {
                await _profileService.AddEducationAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The education has been added.";
            }
            return RedirectToAction(nameof(Edit));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException exception)
        {
            AddSaveError(exception);
        }

        return View("EducationEditor", input);
    }

    // KRAV G4c – utbildning. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
    [Authorize, HttpPost]
    public async Task<IActionResult> RemoveEducation([Range(1, int.MaxValue)] int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        try
        {
            await _profileService.RemoveEducationAsync(_userManager.GetUserId(User)!, id);
            TempData["OperationStatus"] = "Success: The education has been removed.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not remove a CV entry.");
            TempData["OperationStatus"] = "Error: The entry could not be removed. Please try again.";
        }
        return RedirectToAction(nameof(Edit));
    }

    // KRAV G4c – erfarenhet. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddExperience()
    {
        SetEditor("Add experience", nameof(AddExperience));
        return View("ExperienceEditor", new ExperienceInputModel());
    }

    // KRAV G4c – erfarenhet. GET letar endast i den egna erfarenhetslistan och fyller formuläret med postens befintliga värden.
    [Authorize, HttpGet]
    public async Task<IActionResult> EditExperience(int? id)
    {
        var profile = await GetOwnProfileAsync();
        var entry = profile?.Experiences.FirstOrDefault(item => item.Id == id);
        if (entry == null)
        {
            return NotFound();
        }
        SetEditor("Edit experience", nameof(EditExperience));
        return View("ExperienceEditor", new ExperienceInputModel
        {
            Id = entry.Id,
            Employer = entry.Employer,
            Position = entry.Position,
            Description = entry.Description,
            StartDate = entry.StartDate,
            EndDate = entry.EndDate
        });
    }

    // KRAV G4c – erfarenhet. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddExperience(ExperienceInputModel input)
    {
        SetEditor("Add experience", nameof(AddExperience));
        return await SaveExperienceAsync(input, false);
    }

    // KRAV G4c – erfarenhet. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditExperience(ExperienceInputModel input)
    {
        SetEditor("Edit experience", nameof(EditExperience));
        return await SaveExperienceAsync(input, true);
    }

    // Tillägg och redigering delar formulär, validering och felhantering.
    // KRAV G4c – erfarenhet. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
    // ValidationException visas som formulärfel. Saknad/obehörig post ger 404 och databasfel loggas via AddSaveError.
    private async Task<IActionResult> SaveExperienceAsync(ExperienceInputModel input, bool isEdit)
    {
        if (isEdit && (!input.Id.HasValue || input.Id.Value <= 0))
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View("ExperienceEditor", input);
        }

        var entry = new ExperienceDto
        {
            Employer = input.Employer,
            Position = input.Position,
            Description = input.Description,
            StartDate = input.StartDate,
            EndDate = input.EndDate
        };

        // Identity anger ägaren. Business kontrollerar att en post som redigeras tillhör denna profil.
        var userId = _userManager.GetUserId(User)!;
        try
        {
            if (isEdit)
            {
                entry.Id = input.Id.GetValueOrDefault();
                await _profileService.EditExperienceAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The experience has been updated.";
            }
            else
            {
                await _profileService.AddExperienceAsync(userId, entry);
                TempData["OperationStatus"] = "Success: The experience has been added.";
            }
            return RedirectToAction(nameof(Edit));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException exception)
        {
            AddSaveError(exception);
        }

        return View("ExperienceEditor", input);
    }

    // KRAV G4c – erfarenhet. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
    [Authorize, HttpPost]
    public async Task<IActionResult> RemoveExperience([Range(1, int.MaxValue)] int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }
        try
        {
            await _profileService.RemoveExperienceAsync(_userManager.GetUserId(User)!, id);
            TempData["OperationStatus"] = "Success: The experience has been removed.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not remove a CV entry.");
            TempData["OperationStatus"] = "Error: The entry could not be removed. Please try again.";
        }
        return RedirectToAction(nameof(Edit));
    }

    // KRAV G4d – GET visar uppladdningsformuläret och aktuell bildförekomst från den egna profilen.
    [Authorize, HttpGet]
    public async Task<IActionResult> EditImage()
    {
        var profile = await GetOwnProfileAsync();
        if (profile == null)
        {
            return NotFound();
        }
        return View(new ProfileImageInputModel
        {
            ProfileId = profile.Profile.Id,
            HasProfileImage = profile.HasProfileImage
        });
    }

    // KRAV G4d – POST begränsar hela HTTP-begäran till 6 MB, inklusive formulärmetadata. ViewModel och Business begränsar själva filen till 5 MB.
    [Authorize, HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> EditImage(ProfileImageInputModel input)
    {
        if (ModelState.IsValid && input.Image != null)
        {
            try
            {
                // TEKNIK filuppladdning – MemoryStream samlar den validerade filens bytes så Business kan kontrollera bildformat och lagra den i databasen.
                using var stream = new MemoryStream();
                await input.Image.CopyToAsync(stream);
                await _profileService.UpdateImageAsync(_userManager.GetUserId(User)!, new ProfileImageDto
                {
                    ImageData = stream.ToArray(),
                    ContentType = input.Image.ContentType
                });
                TempData["OperationStatus"] = "Success: Your profile picture has been updated.";
                return RedirectToAction(nameof(Edit));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ValidationException exception)
            {
                ModelState.AddModelError(nameof(input.Image), exception.Message);
            }
            catch (DbUpdateException exception)
            {
                AddSaveError(exception);
            }
        }

        var profile = await GetOwnProfileAsync();
        if (profile == null)
        {
            return NotFound();
        }
        input.ProfileId = profile.Profile.Id;
        input.HasProfileImage = profile.HasProfileImage;
        return View(input);
    }

    // KRAV G4d G5 G6 G7 VG3 – direkt bild-URL omfattas av samma synlighet som CV:t. NoStore ber klienten att inte lagra bildsvaret i HTTP-cache.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Image(int id)
    {
        var image = await _profileService.GetImageAsync(id, _userManager.GetUserId(User));
        if (image == null)
        {
            return NotFound();
        }
        // Bilden får inte ligga kvar i webbläsarens cache efter att profilen blivit privat eller inaktiv.
        // TEKNIK HTTP – nosniff ber webbläsaren följa den innehållstyp som servern anger.
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(image.ImageData, image.ContentType);
    }

    // KRAV G4b G4c G4d – gemensamt uppslag för edit-actions. Endast serverns användar-ID skickas till tjänsten.
    private Task<ProfileDetailsDto?> GetOwnProfileAsync()
    {
        return _profileService.GetOwnProfileAsync(_userManager.GetUserId(User)!);
    }

    // KRAV G4b G4c G4d G5 – servern fyller visningsfält och listor på nytt när ett formulär måste visas efter valideringsfel.
    private static void PopulateProfileEdit(ProfileEditViewModel model, ProfileDetailsDto profile)
    {
        model.ProfileId = profile.Profile.Id;
        model.HasProfileImage = profile.HasProfileImage;
        model.Skills = profile.Skills;
        model.Education = profile.Education;
        model.Experiences = profile.Experiences;
        model.Projects = profile.Projects;
    }

    // KRAV G4c – titeln och formulärets POST-action avgör om samma Razor-editor används för tillägg eller redigering.
    private void SetEditor(string title, string formAction)
    {
        ViewData["Title"] = title;
        ViewData["FormAction"] = formAction;
    }

    // TEKNIK felhantering – logga databasens tekniska detaljer på servern och visa ett kort, användbart fel i formuläret.
    private void AddSaveError(DbUpdateException exception)
    {
        _logger.LogError(exception, "Could not save profile data.");
        ModelState.AddModelError(string.Empty, "The changes could not be saved. Check the values and try again.");
    }

    // KRAV VG1 – GUID-cookien ger samma anonyma webbläsare en stabil besöksnyckel utan att behöva spara IP-adress.
    private string GetAnonymousVisitorId()
    {
        if (Guid.TryParse(Request.Cookies[VisitorCookie], out var visitorId))
        {
            return visitorId.ToString("N");
        }
        var id = Guid.NewGuid().ToString("N");
        // HttpOnly skyddar mot direkt JavaScript-läsning, Secure används vid HTTPS och MaxAge anger hur länge samma webbläsare kan kännas igen.
        Response.Cookies.Append(VisitorCookie, id, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromDays(365)
        });
        return id;
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Memberships(bool preview = false)
    {
        ProjectMembershipViewModel model = new ProjectMembershipViewModel();

        IReadOnlyList<ProjectSummaryDto> allProjects = await _projectService.GetProjectsAsync();
        
        foreach (ProjectSummaryDto p in allProjects)
        {
            model.AvailableProjects.Add(p);
        }
        ProfileDetailsDto? profile = await GetOwnProfileAsync();
        if (profile is null) return NotFound();

        foreach (ProjectSummaryDto p in profile.Projects)
        {
            model.SelectedProjectIds.Add(p.Id);
        }

        return View(model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Memberships(ProjectMembershipViewModel input)
    {
        if (!ModelState.IsValid)
        {
            input.AvailableProjects = (List<ProjectSummaryDto>) await _projectService.GetProjectsAsync();
            return View(input);
        }

        if (input.SelectedProjectIds is null || input.SelectedProjectIds.Any(x => x <= 0))
        {
            ModelState.AddModelError("", "Alla valda projekt-ID:n måste ha ett positivt värde!");
            input.AvailableProjects = (List<ProjectSummaryDto>)await _projectService.GetProjectsAsync();
            return View(input);
        }

        string? userId = _userManager.GetUserId(User);
        if (userId is null) return Challenge();

        try { await _projectService.UpdateMembershipsAsync(userId, input.SelectedProjectIds); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (ValidationException ex) {
            ModelState.AddModelError("", ex.Message);
            input.AvailableProjects = (List<ProjectSummaryDto>)await _projectService.GetProjectsAsync();
            return View(input);
        }
        catch (DbUpdateException ex)
        {
            AddSaveError(ex);
            input.AvailableProjects = (List<ProjectSummaryDto>)await _projectService.GetProjectsAsync();
            return View(input);
        }

        return RedirectToAction("Edit");
    }
}
