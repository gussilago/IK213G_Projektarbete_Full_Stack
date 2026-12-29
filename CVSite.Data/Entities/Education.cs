using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: An education entry belongs to a profile through ProfileId. Both dates are optional, so an
// entry can have no dates or be in progress. Web and Business check the date range before saving.
// Data: en utbildningspost för en profil (G4c och G5). ProfileId är den främmande nyckeln.
// Båda datum är valfria. Web och Business ska kontrollera datumintervallet före sparande.
// G4c, G5, VG7: Utbildning hör till en profil. Valfria datum gör att odaterad eller pågående utbildning kan lagras.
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
    public virtual Profile Profile { get; set; } = null!;
}
