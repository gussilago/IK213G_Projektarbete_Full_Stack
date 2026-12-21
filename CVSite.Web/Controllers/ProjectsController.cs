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
        // TODO G10: Anropa IProjectService.GetProjectsAsync, fyll ProjectListViewModel och returnera projektkatalogen.
        //Klar
        var model = new ProjectListViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Project data is not connected yet."))
        {
            model.Projects = DevelopmentPreviewData.Projects();
        }

        model.Projects = (await _projectService.GetProjectsAsync()).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id, bool preview = false)
    {
        // TODO G10/G9: Hämta serverns currentUserId eller null; anropa IProjectService.GetDetailsAsync för synliga deltagare och CanEdit. Returnera NotFound om projektet saknas.
        //Klar
        var model = new ProjectDetailsViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Project details and participants are not loaded yet."))
        {
            var projects = DevelopmentPreviewData.Projects();
            var selectedProject = projects.FirstOrDefault(item => item.Id == id);
            model.Project.Project = selectedProject ?? projects[0];
            model.Project.Participants = DevelopmentPreviewData.Profiles();
            // Projekt 1 illustrerar ägarens redigeringslänk i syntetisk preview.
            // Verkligt ägarskap avgörs senare i Business, aldrig genom detta ID.
            model.Project.CanEdit = User.Identity?.IsAuthenticated == true && model.Project.Project.Id == 1;
        }

        if (id is null) return NotFound();

        string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (currentUserId is null) return Challenge();

        ProjectDetailsDto? dto = await _projectService.GetDetailsAsync(id.Value, currentUserId);
        if (dto is null) return NotFound();

        model.Project = dto;
        return View(model);
    }

    [Authorize, HttpGet]
    public IActionResult Create(bool preview = false)
    {
        // G8: GET visar tom återanvändbar Editor. Authorize krävs för att skapa ett projekt; POST ska anropa IProjectService.
        DevelopmentPreviewData.Prepare(_environment, preview, ViewData, Unavailable);
        ViewData["Title"] = "Create project";
        ViewData["FormAction"] = nameof(Create);
        return View("Editor", new ProjectInputModel());
    }

    [Authorize, HttpGet]
    public IActionResult Edit(int? id, bool preview = false)
    {
        // TODO G9: Kräv angivet id > 0 för verklig redigering. Hämta serverns userId och kontrollera via IProjectService.IsOwnerAsync
        // innan projektfält visas. Returnera Forbid eller NotFound när posten inte får redigeras.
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
        return View("Editor", model);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Create(ProjectInputModel input)
    {
        // TODO G8: Validera ModelState, hämta autentiserat userId, mappa ProjectInputDto och anropa IProjectService.CreateAsync. Vid framgång redirecta till Details med returnerat ID.
        //Klar
        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Create project";
            ViewData["FormAction"] = nameof(Create);
            return View("Editor", input);
        }

        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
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
    public IActionResult Edit(ProjectInputModel input)
    {
        // TODO G9: Kräv input.Id.HasValue och input.Id.Value > 0 samt validera övriga fält; hämta serverns userId och anropa IProjectService.EditAsync.
        // Tjänsten kontrollerar skaparen och sparar. Hantera fel och redirecta till Details vid framgång.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, Unavailable);
    }
}
