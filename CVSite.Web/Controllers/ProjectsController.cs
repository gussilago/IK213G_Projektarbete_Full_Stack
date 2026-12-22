using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        var model = new ProjectListViewModel();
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
        var model = new ProjectInputModel { Id = id };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable))
        {
            var project = DevelopmentPreviewData.Projects().FirstOrDefault(item => item.Id == id);
            if (project?.Id == 1)
            {
                model.Title = project.Title;
                model.Description = project.Description;
            }
        }

        if (id is null || id <= 0) return NotFound();

        string? userId = GetCurrentUserID();
        if (userId is null) return Challenge();

        bool isOwner = await _projectService.IsOwnerAsync(id.Value, userId);

        if (!isOwner)
        {
            return Forbid();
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
            return ValidationProblem(ModelState);
        }

        if (!input.Id.HasValue || input.Id.Value <= 0) return NotFound();

        string? userId = GetCurrentUserID();
        if (userId is null) return Challenge();

        ProjectInputDto dto = new ProjectInputDto
        {
            Title = input.Title,
            Description = input.Description
        };

        await _projectService.EditAsync(input.Id.Value, userId, dto);

        return RedirectToAction(nameof(Details), new { input.Id });
    }

    private string? GetCurrentUserID() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
