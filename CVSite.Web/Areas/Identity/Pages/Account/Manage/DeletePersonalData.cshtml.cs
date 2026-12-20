using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CVSite.Web.Areas.Identity.Pages.Account.Manage;

// Web/Identity: ersätter standardendpointen för permanent radering eftersom VG3 kräver att kontot bevaras.
// Både direkt GET och godkänd POST skickas till den skyddade avaktiveringssidan; Razor Pages kontrollerar antiforgery för POST.
[Authorize]
public class DeletePersonalDataModel : PageModel
{
    public IActionResult OnGet()
    {
        // Visa projektets särskilda avaktiveringsflöde i MVC-området.
        return RedirectToAction("Deactivate", "Account", new { area = "" });
    }

    public IActionResult OnPost()
    {
        // Omdirigera även direkta POST-anrop så att standard-Identitys fysiska borttagning inte kan utföras.
        return RedirectToAction("Deactivate", "Account", new { area = "" });
    }
}
