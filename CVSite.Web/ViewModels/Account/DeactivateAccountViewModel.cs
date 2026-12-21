using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Account;

// Web: formulär för uttrycklig bekräftelse av VG3. IValidatableObject används eftersom bool måste vara true; Required ensamt skulle godta false.
// KRAV VG3 – en markerad kryssruta måste bekräftas på servern, även när JavaScript är avstängt.
public class DeactivateAccountViewModel : IValidatableObject
{
    public bool IsConfirmed { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Körs vid serverns modellvalidering och kopplar felet till bekräftelsefältet.
        if (!IsConfirmed)
        {
            yield return new ValidationResult("Please confirm account deactivation.", new[] { nameof(IsConfirmed) });
        }
    }
}
