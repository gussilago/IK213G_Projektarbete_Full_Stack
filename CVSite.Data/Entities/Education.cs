using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: en utbildningspost för en profil (G4c och G5). ProfileId är den främmande nyckeln.
// Båda datum är valfria. Web och Business ska kontrollera datumintervallet före sparande.
public class Education
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(200)]
    public string Institution { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Qualification { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Profile Profile { get; set; } = null!;
}
