using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CVSite.Web.Areas.Identity.Pages.Account;

// Web: This Identity Razor PageModel checks the form and calls IAccountService. The account and
// private CV profile are saved in one transaction. Identity sets the sign-in cookie afterward.
// Web/Identity: Razor PageModel för G3. Formuläret valideras i Web, registrering sker genom IAccountService
// så att konto och privat CV-profil sparas i samma transaktion, och Identity skapar inloggningscookien efteråt.
[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly IAccountService _accountService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(IAccountService accountService, UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager, ILogger<RegisterModel> logger)
    {
        _accountService = accountService;
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string ReturnUrl { get; private set; } = "/";

    // Only bind these fields from the sign-up form. The form never binds directly to the Identity
    // entity.
    // Endast dessa fält binds från registreringsformuläret. Identity-entiteten binds aldrig direkt.
    public class InputModel
    {
        [Required, StringLength(100)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet(string? returnUrl = null)
    {
        // Set up the sign-up page and a safe local return address.
        // Förbered registreringssidan och en säker lokal returadress.
        SetReturnUrl(returnUrl);
    }

    // Check the form, then use AccountService to create an Identity account and private CV
    // profile.
    // G3: Skapa Identity-konto och privat CV-profil genom AccountService efter formulärets validering.
    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        // POST checks the same local return address as GET before registering.
        // Registreringens POST börjar med att kontrollera samma lokala returadress som vid GET.
        SetReturnUrl(returnUrl);
        // Check Data Annotations and password confirmation before sending data to the sign-up
        // service.
        // Data Annotations och lösenordsbekräftelse kontrolleras innan registreringstjänsten får indata.
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Copy allowed form fields into a DTO for Business.
        // Methods/Teknik: RequestAborted signals cancellation, for example if the client
        // disconnects. AccountService passes the token to the EF save and transaction.
        // Tilldela de tillåtna formulärfälten till en DTO för överföring till Business.
        // TEKNIK CancellationToken – RequestAborted signalerar när HTTP-begäran avbryts, till exempel när klienten kopplar från. AccountService skickar token till EF-sparandet och transaktionen.
        var result = await _accountService.RegisterAsync(new RegistrationInputDto
        {
            Email = Input.Email,
            Password = Input.Password,
            FirstName = Input.FirstName,
            LastName = Input.LastName
        }, HttpContext.RequestAborted);

        // Identity can reject an email already in use or a weak password. Add the errors to
        // ModelState so the form can explain what went wrong.
        // Identity kan exempelvis avvisa ett redan använt e-postnamn eller ett svagt lösenord.
        // Lägg felen i ModelState så att samma formulär visar ett begripligt meddelande.
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }

        // Sign in only after the account and profile are saved and the transaction is committed.
        // Inloggning sker först efter att konto och profil har sparats och transaktionen har bekräftats.
        var user = await _userManager.FindByEmailAsync(Input.Email.Trim());
        if (user == null)
        {
            throw new InvalidOperationException("The registered account could not be found.");
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        _logger.LogInformation("An account was registered.");
        return LocalRedirect(ReturnUrl);
    }

    // Only allow local redirects after sign-up. A returnUrl from the form could otherwise send the
    // user to another site.
    // Tillåt endast lokal omdirigering efter registrering. En godtycklig returnUrl från formuläret
    // får annars kunna skicka användaren vidare till en extern webbplats.
    private void SetReturnUrl(string? returnUrl)
    {
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            ReturnUrl = returnUrl;
        }
        else
        {
            ReturnUrl = Url.Content("~/");
        }
    }
}
