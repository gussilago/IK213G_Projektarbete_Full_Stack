using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: A project's title, description, creator and creation time. The creator can edit it.
// Members is the separate link for people who joined.
// Data: projektets titel, beskrivning, skapare och skapandetid (G1, G8–G10).
// Skaparen avgör redigeringsrätt. Members beskriver deltagande och är en egen relation.
public class Project
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    // Export uses the creator field to find the projects the owner started, whether or not they
    // joined them.
    // VG7: Skaparfältet används för att hitta de egna skapade projekten vid export, oberoende av projektmedlemskap.
    public int CreatedByProfileId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public virtual Profile CreatedByProfile { get; set; } = null!;
    public virtual ICollection<ProjectMembership> Members { get; set; } = new List<ProjectMembership>();
}
