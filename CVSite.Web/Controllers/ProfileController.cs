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

namespace CVSite.Web.Controllers;

// Web: Handles CV pages and forms. Identity tells us who is signed in. Business checks access and
// saves changes.
// Methods/Teknik: MVC, ViewModels and Data Annotations. With async/await the server can do other
// work while waiting for SQL or a file. This covers the profile, CV, image, memberships,
// visibility, visits and export link.
// Web: Tar emot CV- och formuläranrop. Identity visar vem som är inloggad, och Business kontrollerar åtkomst och sparar ändringar.
// Teknik: MVC, ViewModels och Data Annotations. Med async/await kan servern jobba vidare medan den väntar på SQL eller en fil.
// G4b, G4c, G4d, G4e, G5, G6, G7, VG1, VG2, VG7: Profil, CV, bild, medlemskap, synlighet, besök och exportlänk.
public class ProfileController : Controller
{
    private const string VisitorCookie = "CVSite.Visitor";
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IProfileService _profileService;
    private readonly IProjectService _projectService;
    private readonly IProfileVisitService _visitService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(UserManager<ApplicationUser> userManager,
        IProfileService profileService, IProjectService projectService, IProfileVisitService visitService, ILogger<ProfileController> logger)
    {
        _userManager = userManager;
        _profileService = profileService;
        _projectService = projectService;
        _visitService = visitService;
        _logger = logger;
    }

    // For missing or hidden CVs, return 404 before counting a visit.
    // G5, G6, G7, VG1, VG2: CV-visning. Saknade eller otillåtna profiler ger 404 innan besök registreras.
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

        // Business checks the owner before allowing the visit count to be fetched and shown.
        // VG2: Ägarkontrollen i Business avgör om besöksantal får hämtas och visas.
        var model = new ProfileDetailsViewModel { Profile = profile, CanEdit = profile.IsOwner };
        if (profile.IsOwner)
        {
            model.VisitorCount = await _visitService.GetOwnVisitCountAsync(userId!);
        }
        else
        {
            // The form gets the recipient's ID and the active visitor's name from the same checked
            // CV model.
            // G11: Formuläret får mottagarens ID och den aktiva besökarens namn från samma godkända CV-modell.
            model.MessageForm = new SendMessageInputModel
            {
                RecipientProfileId = profile.Profile.Id,
                SenderName = profile.MessageSenderName
            };

            // Only record a visit after the service has checked that the profile is visible.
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

    // The signed-in user's CV shows the visit count and export link. Identity gives us the ID from
    // the session. A URL parameter cannot change which profile is mine.
    // G5, VG2, VG7: Den inloggades egen CV-sida med besöksantal och möjlighet till export.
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

    // GET loads the owner's contact fields, CV lists, picture status and visibility choice.
    // G4b, G4c, G4d, G6: GET hämtar egna kontaktfält, CV-listor, bildförekomst och synlighetsval.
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

    // POST takes only allowed profile fields, checks Data Annotations through ModelState and saves
    // through Business.
    // G4b, G6: POST tar emot tillåtna profilfält, kontrollerar Data Annotations via ModelState och sparar genom Business.
    [Authorize, HttpPost]
    public async Task<IActionResult> Edit(ProfileEditViewModel input)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Identity tells us who owns the profile. The DTO only has editable fields, so
                // other profile IDs or sign-in data cannot be overwritten.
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

        // Load the display lists from the server again if validation fails.
        // När valideringen misslyckas måste visningslistorna fyllas på nytt från servern.
        var profile = await GetOwnProfileAsync();
        if (profile == null)
        {
            return NotFound();
        }
        PopulateProfileEdit(input, profile);
        return View(input);
    }

    // Skill GET shows the shared editor with an empty form.
    // G4c: Kompetens. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddSkill()
    {
        SetEditor("Add skill", nameof(AddSkill));
        return View("SkillEditor", new SkillInputModel());
    }

    // Skill GET looks only in the user's own skills and fills the form with the saved values.
    // G4c: Kompetens. GET letar endast i den egna kompetenslistan och fyller formuläret med postens befintliga värden.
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

    // Skill POST reuses the save method to add a skill.
    // G4c: Kompetens. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddSkill(SkillInputModel input)
    {
        SetEditor("Add skill", nameof(AddSkill));
        return await SaveSkillAsync(input, false);
    }

    // Skill POST reuses the save method to edit a skill.
    // G4c: Kompetens. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditSkill(SkillInputModel input)
    {
        SetEditor("Edit skill", nameof(EditSkill));
        return await SaveSkillAsync(input, true);
    }

    // Add and edit share a form, validation and error handling. Editing a skill needs an ID.
    // ModelState checks the values before sending a DTO to Business. ValidationException becomes a
    // form error. Missing or forbidden entries give 404. AddSaveError logs database errors.
    // Tillägg och redigering delar formulär, validering och felhantering.
    // G4c: Kompetens. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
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

        // Identity identifies the owner. Business checks that the edited entry belongs to that
        // profile.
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

    // A protected POST removes a skill. Business checks the owner before SaveChanges.
    // G4c: Kompetens. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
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

    // Education GET shows the shared editor with an empty form.
    // G4c: Utbildning. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddEducation()
    {
        SetEditor("Add education", nameof(AddEducation));
        return View("EducationEditor", new EducationInputModel());
    }

    // Education GET looks only in the user's own education list and fills the form with the saved
    // values.
    // G4c: Utbildning. GET letar endast i den egna utbildningslistan och fyller formuläret med postens befintliga värden.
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

    // Education POST reuses the save method to add an entry.
    // G4c: Utbildning. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddEducation(EducationInputModel input)
    {
        SetEditor("Add education", nameof(AddEducation));
        return await SaveEducationAsync(input, false);
    }

    // Education POST reuses the save method to edit an entry.
    // G4c: Utbildning. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditEducation(EducationInputModel input)
    {
        SetEditor("Edit education", nameof(EditEducation));
        return await SaveEducationAsync(input, true);
    }

    // Add and edit share a form, validation and error handling. Editing education needs an ID.
    // ModelState checks values before sending a DTO to Business. ValidationException becomes a
    // form error. Missing or forbidden entries give 404. AddSaveError logs database errors.
    // Tillägg och redigering delar formulär, validering och felhantering.
    // G4c: Utbildning. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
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

        // Identity identifies the owner. Business checks that the edited entry belongs to that
        // profile.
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

    // A protected POST removes education. Business checks the owner before SaveChanges.
    // G4c: Utbildning. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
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

    // Work experience GET shows the shared editor with an empty form.
    // G4c: Erfarenhet. GET visar den gemensamma editorvyn med ett tomt formulär.
    [Authorize, HttpGet]
    public IActionResult AddExperience()
    {
        SetEditor("Add experience", nameof(AddExperience));
        return View("ExperienceEditor", new ExperienceInputModel());
    }

    // Work experience GET looks only in the user's own list and fills the form with the saved
    // values.
    // G4c: Erfarenhet. GET letar endast i den egna erfarenhetslistan och fyller formuläret med postens befintliga värden.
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

    // Work experience POST reuses the save method to add an entry.
    // G4c: Erfarenhet. POST återanvänder sparmetoden i tilläggsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> AddExperience(ExperienceInputModel input)
    {
        SetEditor("Add experience", nameof(AddExperience));
        return await SaveExperienceAsync(input, false);
    }

    // Work experience POST reuses the save method to edit an entry.
    // G4c: Erfarenhet. POST återanvänder sparmetoden i redigeringsläge.
    [Authorize, HttpPost]
    public async Task<IActionResult> EditExperience(ExperienceInputModel input)
    {
        SetEditor("Edit experience", nameof(EditExperience));
        return await SaveExperienceAsync(input, true);
    }

    // Add and edit share a form, validation and error handling. Editing work experience needs an
    // ID. ModelState checks values before sending a DTO to Business. ValidationException becomes a
    // form error. Missing or forbidden entries give 404. AddSaveError logs database errors.
    // Tillägg och redigering delar formulär, validering och felhantering.
    // G4c: Erfarenhet. Id krävs vid redigering. ModelState validerar indata innan en DTO skickas till Business.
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

        // Identity identifies the owner. Business checks that the edited entry belongs to that
        // profile.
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

    // A protected POST removes work experience. Business checks the owner before SaveChanges.
    // G4c: Erfarenhet. Borttagning är en skyddad POST. Business verifierar postens ägare före SaveChanges.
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

    // GET shows the upload form and whether the owner's profile already has a picture.
    // G4d: GET visar uppladdningsformuläret och aktuell bildförekomst från den egna profilen.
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

    // POST limits the whole HTTP request to 6 MB, including form data. The ViewModel and Business
    // limit the file to 5 MB.
    // G4d: POST begränsar hela HTTP-begäran till 6 MB, inklusive formulärmetadata. ViewModel och Business begränsar själva filen till 5 MB.
    [Authorize, HttpPost, RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> EditImage(ProfileImageInputModel input)
    {
        if (ModelState.IsValid && input.Image != null)
        {
            try
            {
                // Methods/Teknik: For uploads, MemoryStream holds the file bytes so Business can
                // check the format and store them in the database.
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

    // The direct picture URL uses the same visibility rule as the CV. NoStore tells the client to
    // keep the picture response out of HTTP caches.
    // G4d, G5, G6, G7, VG3: Direkt bild-URL omfattas av samma synlighet som CV:t. NoStore ber klienten att inte lagra bildsvaret i HTTP-cache.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Image(int id)
    {
        var image = await _profileService.GetImageAsync(id, _userManager.GetUserId(User));
        if (image == null)
        {
            return NotFound();
        }
        // Keep the picture out of the browser cache when the profile becomes private or inactive.
        // Methods/Teknik: The nosniff HTTP header tells the browser to use the content type set by
        // the server.
        // Bilden får inte ligga kvar i webbläsarens cache efter att profilen blivit privat eller inaktiv.
        // TEKNIK HTTP – nosniff ber webbläsaren följa den innehållstyp som servern anger.
        Response.Headers["X-Content-Type-Options"] = "nosniff";
        return File(image.ImageData, image.ContentType);
    }

    // Shared profile lookup for edit actions. The service only gets the user ID from the server.
    // G4b, G4c, G4d: Gemensamt uppslag för edit-actions. Endast serverns användar-ID skickas till tjänsten.
    private Task<ProfileDetailsDto?> GetOwnProfileAsync()
    {
        return _profileService.GetOwnProfileAsync(_userManager.GetUserId(User)!);
    }

    // The server fills the display fields and lists again when a form needs to be shown after an
    // error.
    // G4b, G4c, G4d, G5: Servern fyller visningsfält och listor på nytt när ett formulär måste visas efter valideringsfel.
    private static void PopulateProfileEdit(ProfileEditViewModel model, ProfileDetailsDto profile)
    {
        model.ProfileId = profile.Profile.Id;
        model.HasProfileImage = profile.HasProfileImage;
        model.Skills = profile.Skills;
        model.Education = profile.Education;
        model.Experiences = profile.Experiences;
        model.Projects = profile.Projects;
    }

    // The title and POST action let the same Razor editor handle both add and edit.
    // G4c: Titeln och formulärets POST-action avgör om samma Razor-editor används för tillägg eller redigering.
    private void SetEditor(string title, string formAction)
    {
        ViewData["Title"] = title;
        ViewData["FormAction"] = formAction;
    }

    // Methods/Teknik: For save errors, log the database details on the server and show a short
    // message in the form.
    // TEKNIK felhantering – logga databasens tekniska detaljer på servern och visa ett kort, användbart fel i formuläret.
    private void AddSaveError(DbUpdateException exception)
    {
        _logger.LogError(exception, "Could not save profile data.");
        ModelState.AddModelError(string.Empty, "The changes could not be saved. Check the values and try again.");
    }

    // The GUID cookie gives the same anonymous browser a stable visit key without storing its IP
    // address.
    // VG1: GUID-cookien ger samma anonyma webbläsare en stabil besöksnyckel utan att behöva spara IP-adress.
    private string GetAnonymousVisitorId()
    {
        if (Guid.TryParse(Request.Cookies[VisitorCookie], out var visitorId))
        {
            return visitorId.ToString("N");
        }
        var id = Guid.NewGuid().ToString("N");
        // HttpOnly keeps JavaScript from reading the cookie directly. Secure is used with HTTPS.
        // MaxAge sets how long the browser can be recognized.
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

    // The server fills the project list and selects projects already on the owner's CV.
    // G4e: Servern fyller projektalternativen och markerar de projekt som redan finns på ägarens CV.
    [Authorize, HttpGet]
    public async Task<IActionResult> Memberships(CancellationToken cancellationToken)
    {
        var profile = await _profileService.GetOwnProfileAsync(_userManager.GetUserId(User)!, cancellationToken);
        if (profile is null)
        {
            return NotFound();
        }

        return View(new ProjectMembershipViewModel
        {
            AvailableProjects = (await _projectService.GetProjectsAsync(cancellationToken)).ToList(),
            SelectedProjectIds = profile.Projects.Select(project => project.Id).ToList()
        });
    }

    // An empty selection removes every membership. Business checks the projects before saving the
    // changes.
    // G4e: Ett tomt urval tar bort alla medlemskap. Business kontrollerar projekten innan ändringarna sparas.
    [Authorize, HttpPost]
    public async Task<IActionResult> Memberships(ProjectMembershipViewModel input, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            string? userId = _userManager.GetUserId(User);
            if (userId is null)
            {
                return Challenge();
            }

            try
            {
                await _projectService.UpdateMembershipsAsync(userId, input.SelectedProjectIds, cancellationToken);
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
        }

        // The options come from the server, including when the form is shown again after an error.
        // G4e: Alternativen kommer från servern även när formuläret visas igen efter ett fel.
        input.AvailableProjects = (await _projectService.GetProjectsAsync(cancellationToken)).ToList();
        return View(input);
    }
}
