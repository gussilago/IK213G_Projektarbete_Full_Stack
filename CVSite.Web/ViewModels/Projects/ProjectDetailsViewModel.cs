using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Projects;

// Web: Holds the project details DTO with visible members and whether to show the edit button.
// Business checks the creator even if the button is shown.
// Web: innehåller projektets detalj-DTO med godkända deltagare och redigeringsrätt. Kontroll av skaparen sker i Business även när edit-knappen visas.
public class ProjectDetailsViewModel
{
    public ProjectDetailsDto Project { get; set; } = new();
}
