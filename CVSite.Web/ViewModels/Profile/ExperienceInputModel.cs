using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Profile;

// Web: Use one editor to add and edit work experience by making ID optional. Data Annotations
// check each field. IValidatableObject compares the dates before calling Business.
// Web: formulär för tillägg och ändring av erfarenhet. Valfritt Id återanvänder editorvyn. Data Annotations och datumkontroll måste passera före Business-anrop.
// G4c: Data Annotations validerar enskilda fält; IValidatableObject används när två egenskaper behöver jämföras.
public class ExperienceInputModel : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required, StringLength(200)]
    public string Employer { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Position { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    // The date check can return a ValidationResult for EndDate so Razor shows the error next to
    // the right field.
    // G4c: Datumregeln kan lämna ett ValidationResult som kopplas till EndDate så att Razor visar felet vid rätt fält.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Leave the end date blank for an ongoing job. When both dates are set, the end date must
        // be on or after the start date.
        // Slutdatum får vara tomt vid pågående erfarenhet. Om båda datum anges måste slutdatum vara samma dag eller senare.
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value < StartDate.Value)
        {
            yield return new ValidationResult("The end date cannot be before the start date.", new[] { nameof(EndDate) });
        }
    }
}
