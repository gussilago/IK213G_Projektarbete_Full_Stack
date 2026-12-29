using CVSite.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers.Api;

// Web: Sends project summaries as JSON.
// Methods/Teknik: Route and HttpGet set the Web API addresses. The latest project endpoint sends
// 404 when there are no projects.
// Web: Skickar projektöversikter som JSON.
// Teknik: Web API. Route och HttpGet anger adresserna, och senaste projekt ger 404 om listan är tom.
// Web API: Projektlistan och senaste projektet.
[ApiController]
[Route("api/projects")]
public class ProjectsApiController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsApiController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET /api/projects returns HTTP 200 even if the list is empty.
    // GET /api/projects – en tom lista returneras också med HTTP 200.
    [HttpGet]
    public async Task<IActionResult> GetProjects(CancellationToken cancellationToken)
    {
        var projects = await _projectService.GetProjectsAsync(cancellationToken);
        return Ok(projects);
    }

    // GET /api/projects/latest returns HTTP 404 if there is no project. The DTO holds no member or
    // Identity data.
    // GET /api/projects/latest – HTTP 404 om inget projekt finns. DTO:n innehåller inga deltagar- eller Identity-uppgifter.
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatest(CancellationToken cancellationToken)
    {
        var project = await _projectService.GetLatestAsync(cancellationToken);
        if (project == null)
        {
            return NotFound();
        }

        return Ok(project);
    }
}
