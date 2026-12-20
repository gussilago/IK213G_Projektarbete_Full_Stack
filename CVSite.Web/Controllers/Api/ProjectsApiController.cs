using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers.Api;

// Web: reserverad API-controller för datautbyte mellan webbapplikationer enligt kursplanens Web API-mål.
[ApiController]
[Route("api/projects")]
public class ProjectsApiController : ControllerBase
{
    // TODO Web API: Injicera IProjectService när tjänsterna är klara.
    // GET /api/projects returnerar godkända ProjectSummaryDto-objekt som JSON.
    // GET /api/projects/latest returnerar senaste projektet eller NotFound.
    // Tjänsten måste kontrollera synlighet om deltagaruppgifter senare exponeras.
}
