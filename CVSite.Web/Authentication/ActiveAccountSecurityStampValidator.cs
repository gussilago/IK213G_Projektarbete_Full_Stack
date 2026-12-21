using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CVSite.Web.Authentication;

// Web/Identity: kontrollerar redan inloggade användares aktuella kontostatus vid cookie-validering (VG3).
// En tidigare utfärdad cookie skulle annars kunna vara giltig efter avaktivering. Ramverket anropar
// ValidateAsync vid autentisering av en begäran; standardvalideringen av säkerhetsstämpeln bevaras.
public class ActiveAccountSecurityStampValidator : SecurityStampValidator<ApplicationUser>
{
    // Vidarebefordra Identitys vanliga beroenden så att endast den särskilda kontostatuskontrollen utökas.
    public ActiveAccountSecurityStampValidator(
        IOptions<SecurityStampValidatorOptions> options,
        SignInManager<ApplicationUser> signInManager,
        ILoggerFactory logger)
        : base(options, signInManager, logger)
    {
    }

    // KRAV VG3 – verifiera aktivitetsstatus även för redan utfärdade cookies. En gammal session får inte ge åtkomst när kontot avaktiverats.
    public override async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        // Hämta användaren från databasen med den identitet som finns i cookien.
        // En gammal cookie kan finnas kvar även när kontot har ändrats eller saknas.
        ApplicationUser? user = null;
        if (context.Principal != null)
        {
            user = await SignInManager.UserManager.GetUserAsync(context.Principal);
        }

        if (user is null || !user.IsActive)
        {
            // RejectPrincipal ogiltigförklarar identiteten i den aktuella begäran.
            // SignOut tar bort befintliga autentiseringscookies, inklusive eventuell 2FA-remember-cookie.
            context.RejectPrincipal();
            await SignInManager.SignOutAsync();
            await context.HttpContext.SignOutAsync(IdentityConstants.TwoFactorRememberMeScheme);
            return;
        }

        // Identity kontrollerar fortfarande security stamp och förnyar cookien enligt sina ordinarie regler.
        // TEKNIK security stamp – Identitys identifierare kan ändras vid kontohändelser. Den normala cookievalideringen körs fortfarande för aktiva konton.
        await base.ValidateAsync(context);
    }
}
