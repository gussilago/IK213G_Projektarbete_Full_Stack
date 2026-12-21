using CVSite.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers.Api;

// KRAV Web API – datautbyte mellan webbapplikationer. Endast projektöversikter lämnas ut som JSON.
// TEKNIK Web API – Route och HttpGet anger adresserna. Ok returnerar projektöversikter som JSON och NotFound ger HTTP 404.
[ApiController]
[Route("api/projects")]
public class ProjectsApiController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsApiController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    // GET /api/projects – en tom lista returneras också med HTTP 200.
    [HttpGet]
    public async Task<IActionResult> GetProjects(CancellationToken cancellationToken)
    {
        var projects = await _projectService.GetProjectsAsync(cancellationToken);
        return Ok(projects);
    }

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
