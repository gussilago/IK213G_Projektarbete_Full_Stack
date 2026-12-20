using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: en arbetslivserfarenhet i profilens CV (G4c och G5). Varje profil kan ha flera poster.
// Datum kan lämnas öppna, exempelvis när arbetet fortfarande pågår.
public class Experience
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(200)]
    public string Employer { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Position { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Profile Profile { get; set; } = null!;
}
