using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CVSite.Web.Authentication;

// Web: Checks that the account is still active when a request uses a sign-in cookie.
// Methods/Teknik: Identity still runs its usual checks. Checking status makes sure old sessions
// stop working after deactivation.
// Web: Kontrollerar att ett konto fortfarande är aktivt när en befintlig inloggningscookie används.
// Teknik: Identitys vanliga validering körs också. Vi kollar kontostatus så att en gammal cookie inte räcker efter avaktivering.
// VG3: Avaktivering gäller även befintliga sessioner.
public class ActiveAccountSecurityStampValidator : SecurityStampValidator<ApplicationUser>
{
    // Pass Identity's usual dependencies to the base class. Only the account status check changes.
    // Vidarebefordra Identitys vanliga beroenden så att endast den särskilda kontostatuskontrollen utökas.
    public ActiveAccountSecurityStampValidator(
        IOptions<SecurityStampValidatorOptions> options,
        SignInManager<ApplicationUser> signInManager,
        ILoggerFactory logger)
        : base(options, signInManager, logger)
    {
    }

    // Check account status for cookies already issued. A deactivated account should lose access in
    // old sessions too.
    // VG3: Verifiera aktivitetsstatus även för redan utfärdade cookies. En gammal session får inte ge åtkomst när kontot avaktiverats.
    public override async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        // Get the user from the database using the identity in the cookie. An old cookie may still
        // be there if the account changed or was removed.
        // Hämta användaren från databasen med den identitet som finns i cookien.
        // En gammal cookie kan finnas kvar även när kontot har ändrats eller saknas.
        ApplicationUser? user = null;
        if (context.Principal != null)
        {
            user = await SignInManager.UserManager.GetUserAsync(context.Principal);
        }

        if (user is null || !user.IsActive)
        {
            // RejectPrincipal clears the identity for this request. SignOut removes sign-in
            // cookies, including the cookie that remembers two-factor sign-in.
            // RejectPrincipal ogiltigförklarar identiteten i den aktuella begäran.
            // SignOut tar bort befintliga autentiseringscookies, inklusive eventuell 2FA-remember-cookie.
            context.RejectPrincipal();
            await SignInManager.SignOutAsync();
            await context.HttpContext.SignOutAsync(IdentityConstants.TwoFactorRememberMeScheme);
            return;
        }

        // Methods/Teknik: Identity checks the security stamp and renews the cookie as usual for
        // active accounts. The stamp can change when things change on the account.
        // Identity kontrollerar fortfarande security stamp och förnyar cookien enligt sina ordinarie regler.
        // TEKNIK security stamp – Identitys identifierare kan ändras vid kontohändelser. Den normala cookievalideringen körs fortfarande för aktiva konton.
        await base.ValidateAsync(context);
    }
}
