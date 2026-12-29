using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Web.ViewModels.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Controllers;

// Web: Shows projects and handles the forms to create and edit them. Business checks who can edit
// each project.
// Methods/Teknik: MVC, ViewModels and ModelState.
// Web: Visar projekt och tar emot formulären för att skapa och redigera dem.
// Teknik: MVC, ViewModels och ModelState. Business kontrollerar vem som får ändra projektet.
// G8, G9, G10: Skapa, redigera och visa projekt.
public class ProjectsController : Controller
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new ProjectListViewModel
        {
            Projects = (await _projectService.GetProjectsAsync(cancellationToken)).ToList()
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id, CancellationToken cancellationToken)
    {
        if (id is null or <= 0)
        {
            return NotFound();
        }

        var project = await _projectService.GetDetailsAsync(id.Value, GetCurrentUserId(), cancellationToken);
        if (project is null)
        {
            return NotFound();
        }

        return View(new ProjectDetailsViewModel { Project = project });
    }

    [Authorize, HttpGet]
    public IActionResult Create()
    {
        // The same editor creates and edits projects, using different POST addresses.
        // G8: Samma editor används för att skapa och redigera, med olika POST-adresser.
        return ShowEditor("Create project", nameof(Create), new ProjectInputModel());
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (id is null or <= 0)
        {
            return NotFound();
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }

        // Gets the current title and description for editing.
        //Hämtar nuvarande title och beskrivning för redigering.
        var details = await _projectService.GetDetailsAsync(id.Value, userId, cancellationToken);
        if (details is null)
        {
            return NotFound();
        }

        // The same project lookup tells us if the active profile owns the project.
        // G9: Samma projektuppslag visar om den aktiva profilen äger projektet.
        if (!details.CanEdit)
        {
            return Forbid();
        }

        return ShowEditor("Edit project", nameof(Edit), new ProjectInputModel
        {
            Id = details.Project.Id,
            Title = details.Project.Title,
            Description = details.Project.Description
        });
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Create(ProjectInputModel input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ShowEditor("Create project", nameof(Create), input);
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }

        try
        {
            var id = await _projectService.CreateAsync(userId, new ProjectInputDto
            {
                Title = input.Title,
                Description = input.Description
            }, cancellationToken);
            if (id == 0)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "The project could not be created. Please try again.");
        }

        return ShowEditor("Create project", nameof(Create), input);
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Edit(ProjectInputModel input, CancellationToken cancellationToken)
    {
        if (input.Id is null or <= 0)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return ShowEditor("Edit project", nameof(Edit), input);
        }

        var userId = GetCurrentUserId();
        if (userId is null)
        {
            return Challenge();
        }

        try
        {
            // Hiding the Edit button is not enough. Business checks the owner again when the form
            // is sent.
            // G9: Det räcker inte att gömma Edit-knappen. Business kollar ägaren igen när formuläret skickas.
            await _projectService.EditAsync(input.Id.Value, userId, new ProjectInputDto
            {
                Title = input.Title,
                Description = input.Description
            }, cancellationToken);
            return RedirectToAction(nameof(Details), new { id = input.Id.Value });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (ValidationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "The project could not be updated. Please try again.");
        }

        return ShowEditor("Edit project", nameof(Edit), input);
    }

    private IActionResult ShowEditor(string title, string action, ProjectInputModel input)
    {
        ViewData["Title"] = title;
        ViewData["FormAction"] = action;
        return View("Editor", input);
    }

    private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
}
