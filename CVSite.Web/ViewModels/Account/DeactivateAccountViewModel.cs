using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Account;

// Web: The form asks the user to confirm deactivation. IValidatableObject checks that the bool is
// true. Required alone would allow false. The server checks the box even if JavaScript is off.
// Web: formulär för uttrycklig bekräftelse av VG3. IValidatableObject används eftersom bool måste vara true; Required ensamt skulle godta false.
// VG3: En markerad kryssruta måste bekräftas på servern, även när JavaScript är avstängt.
public class DeactivateAccountViewModel : IValidatableObject
{
    public bool IsConfirmed { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Runs during server-side model validation and links the error to the confirmation field.
        // Körs vid serverns modellvalidering och kopplar felet till bekräftelsefältet.
        if (!IsConfirmed)
        {
            yield return new ValidationResult("Please confirm account deactivation.", new[] { nameof(IsConfirmed) });
        }
    }
}
