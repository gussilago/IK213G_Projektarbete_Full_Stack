using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: en kompetens i en profils CV (G4c, G5, VG5 och VG6). Name visas för besökaren.
// NormalizedName används för konsekvent sökning och för att undvika dubbletter inom samma profil.
public class Skill
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string NormalizedName { get; set; } = string.Empty;

    public Profile Profile { get; set; } = null!;
}
