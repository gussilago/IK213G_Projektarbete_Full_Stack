using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CVSite.Web.Authentication;

// Web: Identity checks the password and we check account status before sign-in. Deactivated
// accounts cannot sign in.
// Methods/Teknik: We inherit from SignInManager and keep its usual checks.
// Web: Identity kontrollerar lösenordet. Vi lägger till en kontroll att kontot fortfarande är aktivt före inloggning.
// Teknik: Arv från SignInManager. Basklassens vanliga kontroller används också.
// G2, VG3: Ett avaktiverat konto får inte logga in.
public class ActiveAccountSignInManager : SignInManager<ApplicationUser>
{
    // Identity provides the dependencies. We pass them to the base class because we only change
    // the status check.
    // Identity sköter beroendena. Vi skickar dem vidare till basklassen eftersom vi bara ändrar kontostatuskontrollen.
    public ActiveAccountSignInManager(
        UserManager<ApplicationUser> userManager,
        IHttpContextAccessor contextAccessor,
        IUserClaimsPrincipalFactory<ApplicationUser> claimsFactory,
        IOptions<IdentityOptions> optionsAccessor,
        ILogger<SignInManager<ApplicationUser>> logger,
        IAuthenticationSchemeProvider schemes,
        IUserConfirmation<ApplicationUser> confirmation)
        : base(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
    {
    }

    // The override checks account status first. Calling base keeps Identity's normal sign-in
    // rules.
    // G2, VG3: Override lägger till aktivitetskontrollen före Identitys ordinarie inloggningsregler. base-anropet behåller standardfunktionaliteten.
    public override async Task<bool> CanSignInAsync(ApplicationUser user)
    {
        // Reject inactive accounts right away. For active accounts, let Identity run its usual
        // checks.
        // Avvisa inaktivt konto direkt. För aktiva konton låter vi Identity utföra sina ordinarie kontroller.
        if (!user.IsActive)
        {
            return false;
        }

        return await base.CanSignInAsync(user);
    }
}
