using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: projektets titel, beskrivning, skapare och skapandetid (G1, G8–G10).
// Skaparen avgör redigeringsrätt. Members beskriver deltagande och är en egen relation.
public class Project
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    // KRAV VG7 – skaparfältet används för att hitta de egna skapade projekten vid export, oberoende av projektmedlemskap.
    public int CreatedByProfileId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public virtual Profile CreatedByProfile { get; set; } = null!;
    public virtual ICollection<ProjectMembership> Members { get; set; } = new List<ProjectMembership>();
}
