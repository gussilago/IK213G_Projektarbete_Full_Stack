using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Projects;

// Web: ProjectsController gives the catalogue view this list of project summary DTOs.
// Web: lista över projektöversiktens DTO:er som ProjectsController lämnar till katalogvyn.
public class ProjectListViewModel
{
    public List<ProjectSummaryDto> Projects { get; set; } = new();
}
