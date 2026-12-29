using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: A skill belongs to the profile named by ProfileId. Visitors see Name. The calculated
// NormalizedName is used for consistent searches, comparisons and duplicate checks within a
// profile.
// Data: en kompetens i en profils CV (G4c, G5, VG5 och VG6). Name visas för besökaren.
// NormalizedName används för konsekvent sökning och för att undvika dubbletter inom samma profil.
// G4c, G5, VG6: ProfileId anger ägaren; NormalizedName är ett beräknat värde som används i jämförelser och sökning.
public class Skill
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string NormalizedName { get; set; } = string.Empty;

    public virtual Profile Profile { get; set; } = null!;
}
