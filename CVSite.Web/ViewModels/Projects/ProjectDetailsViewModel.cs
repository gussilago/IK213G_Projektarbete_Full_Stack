using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Projects;

// Web: innehåller projektets detalj-DTO med godkända deltagare och redigeringsrätt. Kontroll av skaparen sker i Business även när edit-knappen visas.
public class ProjectDetailsViewModel
{
    public ProjectDetailsDto Project { get; set; } = new();
}
