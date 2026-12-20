using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Profile;

// Web: gemensamt formulär för att lägga till eller redigera utbildning. Id kan vara null vid tillägg. Data Annotations validerar fält och IValidatableObject jämför datumen.
public class EducationInputModel : IValidatableObject
{
    [Range(1, int.MaxValue)]
    public int? Id { get; set; }

    [Required, StringLength(200)]
    public string Institution { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Qualification { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [DataType(DataType.Date)]
    public DateTime? StartDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Slutdatum kontrolleras bara när båda datum har angetts. Ett pågående eller odaterat CV-fält är tillåtet; felet visas vid EndDate.
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value < StartDate.Value)
        {
            yield return new ValidationResult("The end date cannot be before the start date.", new[] { nameof(EndDate) });
        }
    }
}
