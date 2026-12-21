using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Controllers;

// Web: bekräftelsesida och utloggning för VG3. Business sparar avaktiveringen, Identity fastställer ägaren.
// KRAV VG3 – kontots ägare bekräftar avaktivering via Identity, Business och MVC-formuläret.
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

    // KRAV VG3 – GET visar konsekvenserna och bekräftelseformuläret. Kontoändringen sker först via POST.
    [HttpGet]
    public IActionResult Deactivate()
    {
        return View(new DeactivateAccountViewModel());
    }

    // KRAV VG3 – bekräftelsen valideras på servern. Sparandet måste lyckas innan användaren loggas ut.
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
        // KRAV VG3 – visa formuläret igen om Business eller databasen inte kan spara avaktiveringen.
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

        // KRAV VG3 – logga ut nuvarande session först efter att avaktiveringen sparats. TempData visar status efter omdirigeringen.
        await _signInManager.SignOutAsync();
        TempData["OperationStatus"] = "Success: Your account has been deactivated.";
        return RedirectToAction("Index", "Home");
    }
}
