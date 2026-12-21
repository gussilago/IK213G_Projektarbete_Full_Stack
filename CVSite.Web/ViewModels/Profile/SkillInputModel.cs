using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Profile;

// Web: formulär för kompetensnamn med valfritt ID vid tillägg. Business normaliserar och kontrollerar unikhet för ägaren.
// KRAV G4c – Range validerar postens ID om det anges. Required och StringLength begränsar kompetensnamnet på servern.
public class SkillInputModel
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
