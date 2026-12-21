using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace CVSite.Web.Authentication;

// Web/Identity: kompletterar ramverkets SignInManager med IsActive för VG3. Identitys lösenordskontroll
// anropar CanSignInAsync innan inloggningen godkänns. Utan kontrollen skulle ett avaktiverat konto
// kunna logga in med giltigt lösenord. Basklassens vanliga skydd ska fortsätta gälla.
public class ActiveAccountSignInManager : SignInManager<ApplicationUser>
{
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

    // KRAV G2 VG3 – override lägger till aktivitetskontrollen före Identitys ordinarie inloggningsregler. base-anropet behåller standardfunktionaliteten.
    public override async Task<bool> CanSignInAsync(ApplicationUser user)
    {
        // Avvisa inaktivt konto direkt. För aktiva konton låter vi Identity utföra sina ordinarie kontroller.
        if (!user.IsActive)
        {
            return false;
        }

        return await base.CanSignInAsync(user);
    }
}
