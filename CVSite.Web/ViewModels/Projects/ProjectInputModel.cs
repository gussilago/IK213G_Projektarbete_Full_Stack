using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Projects;

// Web: gemensamt Create/Edit-formulär. Titel och beskrivning valideras här; ID är valfritt vid skapande och befintligt ID måste verifieras vid redigering.
public class ProjectInputModel
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;
}
