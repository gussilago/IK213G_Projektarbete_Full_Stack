using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Profile;

// Web: The checkbox form sends selected project IDs. The server fills the list of options.
// BindNever keeps the form from setting the options.
// Web: checkbox-formuläret innehåller valda projekt-ID:n och en serverfylld lista över alternativ. BindNever förhindrar att alternativen skrivs från formuläret.
public class ProjectMembershipViewModel : IValidatableObject
{
    public List<int> SelectedProjectIds { get; set; } = new();

    [BindNever]
    public List<ProjectSummaryDto> AvailableProjects { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // An empty selection is allowed. Database IDs must be positive. Business still checks the
        // projects exist and the owner can change memberships.
        // Ett tomt urval är giltigt. Positiva ID:n behövs för databasnycklar; Business måste sedan kontrollera att projekten existerar och ägaren får ändra medlemskap.
        if (SelectedProjectIds.Any(id => id <= 0))
        {
            yield return new ValidationResult("Select valid project entries.", new[] { nameof(SelectedProjectIds) });
        }
    }
}
