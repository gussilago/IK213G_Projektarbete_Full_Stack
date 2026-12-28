using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Web.ViewModels.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace CVSite.Web.Controllers;

// Web: projektkatalog, detaljsida och skyddad editor för G8–G10. IProjectService ska avgöra skaparens rättigheter;
// GET renderar data, POST validerar och begär ändring via tjänsten.
public class ProjectsController : Controller
{
    private const string Unavailable = "Project changes are not available yet.";
    private readonly IWebHostEnvironment _environment;
    private readonly IProjectService _projectService;

    public ProjectsController(IWebHostEnvironment environment, IProjectService projectService)
    {
        _environment = environment;
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(bool preview = false)
    {
        ProjectListViewModel model = new ProjectListViewModel();
        model.Projects = (await _projectService.GetProjectsAsync()).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id, bool preview = false)
    {
        var model = new ProjectDetailsViewModel();

        if (id is null) return NotFound();

        string? currentUserId = GetCurrentUserID();

        ProjectDetailsDto? dto = await _projectService.GetDetailsAsync(id.Value, currentUserId);
        if (dto is null) return NotFound();

        model.Project = dto;
        return View(model);
    }

    [Authorize, HttpGet]
    public IActionResult Create(bool preview = false)
    {
        // G8: GET visar tom återanvändbar Editor. Authorize krävs för att skapa ett projekt; POST ska anropa IProjectService.
        ViewData["Title"] = "Create project";
        ViewData["FormAction"] = nameof(Create);
        return View("Editor", new ProjectInputModel());
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Edit(int? id, bool preview = false)
    {
        ViewData["Title"] = "Edit project";
        ViewData["FormAction"] = nameof(Edit);
 
        if (id is null || id <= 0) return NotFound();

        string? userId = GetCurrentUserID();
        if (userId is null) return Challenge();

        bool isOwner = await _projectService.IsOwnerAsync(id.Value, userId);

        if (!isOwner)
        {
            return Forbid();
        }

        ProjectInputModel model = new ProjectInputModel { Id = id };

        //Hämtar nuvarande title och beskrivning för redigering.
        ProjectDetailsDto? dto = await _projectService.GetDetailsAsync(id.Value, userId);
        if (dto is not null)
        {
            model.Title = dto.Project.Title;
            model.Description = dto.Project.Description;
        }

        return View("Editor", model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Create(ProjectInputModel input)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Create project";
            ViewData["FormAction"] = nameof(Create);
            return View("Editor", input);
        }

        string? userId = GetCurrentUserID();
        if (userId is null) return Challenge();

        ProjectInputDto dto = new ProjectInputDto
        {
            Title = input.Title,
            Description = input.Description,
        };

        int id = await _projectService.CreateAsync(userId, dto);
        if (id == 0)
        {
            ModelState.AddModelError("", "Projektet Kunde inte skapas.");
            ViewData["Title"] = "Create project";
            ViewData["FormAction"] = nameof(Create);
            return View("Editor", input);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Edit(ProjectInputModel input)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit project";
            ViewData["FormAction"] = nameof(Edit);
            return View("Editor", input);
        }

        if (!input.Id.HasValue || input.Id.Value <= 0) return NotFound();

        string? userId = GetCurrentUserID();
        if (userId is null) return Challenge();

        ProjectInputDto dto = new ProjectInputDto
        {
            Title = input.Title,
            Description = input.Description
        };

        try { await _projectService.EditAsync(input.Id.Value, userId, dto); }
        catch (KeyNotFoundException) { return NotFound(); }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (ValidationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewData["Title"] = "Edit project";
            ViewData["FormAction"] = nameof(Edit);
            return View("Editor", input);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Projektet kunde inte uppdateras.");
            ViewData["Title"] = "Edit project";
            ViewData["FormAction"] = nameof(Edit);
            return View("Editor", input);
        }

        return RedirectToAction(nameof(Details), new { input.Id });
    }

    private string? GetCurrentUserID() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
