using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Profile;

// Web: The skill name form has an optional ID when adding. Business normalizes the skill and
// checks it is unique for the owner. Range checks the ID if given. Required and StringLength check
// the name on the server.
// Web: formulär för kompetensnamn med valfritt ID vid tillägg. Business normaliserar och kontrollerar unikhet för ägaren.
// G4c: Range validerar postens ID om det anges. Required och StringLength begränsar kompetensnamnet på servern.
public class SkillInputModel
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}
