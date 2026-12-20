using CVSite.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: skyddad bekräftelsesida för kontoavaktivering (VG3). Identity fastställer vem som är inloggad;
// framtida IAccountService samordnar avaktiveringen och ägarens befintliga data.
[Authorize]
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Deactivate()
    {
        // GET visar bekräftelseformuläret. Själva statusändringen får endast ske efter bekräftad POST.
        ViewData["SkeletonNotice"] = "Account deactivation is not available yet.";
        return View(new DeactivateAccountViewModel());
    }

    [HttpPost]
    public IActionResult Deactivate(DeactivateAccountViewModel input)
    {
        // TODO VG3: Efter ModelState-kontroll, hämta userId med UserManager.GetUserId(User) och anropa IAccountService.DeactivateAsync.
        // Visa begripligt fel vid misslyckad avaktivering och behåll sessionen. Logga ut och omdirigera först när avaktiveringen lyckats.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, "Account deactivation is not available yet.");
    }
}
