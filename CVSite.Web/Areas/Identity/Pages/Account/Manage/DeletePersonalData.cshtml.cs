using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CVSite.Web.Areas.Identity.Pages.Account.Manage;

// Web: The Identity page replaces the standard permanent delete page so the account stays. Both
// direct GET and valid POST go to the protected deactivation page. Razor Pages checks the
// antiforgery token on POST.
// Web/Identity: ersätter standardendpointen för permanent radering eftersom VG3 kräver att kontot bevaras.
// Både direkt GET och godkänd POST skickas till den skyddade avaktiveringssidan; Razor Pages kontrollerar antiforgery för POST.
[Authorize]
public class DeletePersonalDataModel : PageModel
{
    // The old Identity delete page leads to the deactivation confirmation.
    // VG3: Identitys gamla raderingssida leder till bekräftelse för avaktivering.
    public IActionResult OnGet()
    {
        // Show the project's own deactivation flow in the MVC area.
        // Visa projektets särskilda avaktiveringsflöde i MVC-området.
        return RedirectToAction("Deactivate", "Account", new { area = "" });
    }

    // Redirect a direct, protected POST too. It does not call permanent account deletion.
    // VG3: Även direkt skyddat POST-anrop omdirigeras. Ingen fysisk kontoradering anropas.
    public IActionResult OnPost()
    {
        // Redirect direct POST requests too so the normal Identity delete cannot run.
        // Omdirigera även direkta POST-anrop så att standard-Identitys fysiska borttagning inte kan utföras.
        return RedirectToAction("Deactivate", "Account", new { area = "" });
    }
}
