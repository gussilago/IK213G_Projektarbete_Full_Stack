using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Controllers;

// Web: Shows the confirmation and signs the owner out after Business deactivates the account.
// Methods/Teknik: MVC, Identity and form validation.
// Web: Visar bekräftelsen och loggar ut användaren när Business har avaktiverat kontot.
// Teknik: MVC, Identity och formulärvalidering.
// VG3: Kontots ägare bekräftar avaktiveringen.
[Authorize]
public class AccountController : Controller
{
    private readonly IAccountService _accountService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;

    public AccountController(IAccountService accountService, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, ILogger<AccountController> logger)
    {
        _accountService = accountService;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    // GET shows what will happen and the confirmation form. POST makes the change.
    // VG3: GET visar konsekvenserna och bekräftelseformuläret. Kontoändringen sker först via POST.
    [HttpGet]
    public IActionResult Deactivate()
    {
        return View(new DeactivateAccountViewModel());
    }

    // The server checks the confirmation. The save must work before signing the user out.
    // VG3: Bekräftelsen valideras på servern. Sparandet måste lyckas innan användaren loggas ut.
    [HttpPost]
    public async Task<IActionResult> Deactivate(DeactivateAccountViewModel input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        try
        {
            await _accountService.DeactivateAsync(_userManager.GetUserId(User)!);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        // Show the form again if Business or the database cannot save the change.
        // VG3: Visa formuläret igen om Business eller databasen inte kan spara avaktiveringen.
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Could not deactivate the account.");
            ModelState.AddModelError(string.Empty, "The account could not be deactivated. Please try again.");
            return View(input);
        }
        catch (DbUpdateException exception)
        {
            _logger.LogError(exception, "Could not deactivate the account.");
            ModelState.AddModelError(string.Empty, "The account could not be deactivated. Please try again.");
            return View(input);
        }

        // Sign out of the current session after saving the change. TempData shows the status after
        // the redirect.
        // VG3: Logga ut nuvarande session först efter att avaktiveringen sparats. TempData visar status efter omdirigeringen.
        await _signInManager.SignOutAsync();
        TempData["OperationStatus"] = "Success: Your account has been deactivated.";
        return RedirectToAction("Index", "Home");
    }
}
