using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CVSite.Business.Services;

// Business: samordnar Identitys konto och CV-profilens persistens. UserManager ansvarar för validering och hashning;
// repository lägger till profilen och IUnitOfWork sparar relationen. Samma transaktion behövs för båda.
// KRAV G3 VG3 – skapa konto och profil tillsammans, samt avaktivera kontot genom Identity utan fysisk radering.
public class AccountService : IAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AccountService(UserManager<ApplicationUser> userManager, IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    // KRAV G3 – registreringen samordnar Identity och profilrepositoryt med en transaktion, så att båda posterna sparas tillsammans.
    public async Task<IdentityResult> RegisterAsync(RegistrationInputDto input, CancellationToken cancellationToken = default)
    {
        // G3: kontrollera och trimma profilnamnen. Identity validerar e-post, unika konton och lösenord separat.
        var firstName = input.FirstName.Trim();
        var lastName = input.LastName.Trim();
        if (firstName.Length == 0 || firstName.Length > 100 ||
            lastName.Length == 0 || lastName.Length > 100)
        {
            return IdentityResult.Failed(new IdentityError
            {
                Code = "InvalidName",
                Description = "First and last names must contain 1 to 100 characters."
            });
        }

        var user = new ApplicationUser
        {
            UserName = input.Email.Trim(),
            Email = input.Email.Trim()
        };

        // Identity sparar användaren först. Om profilen sedan inte kan sparas återställs också kontot.
        // Transaktionen avvecklas vid fel eller tidigt metodavslut. Commit gör båda posterna beständiga.
        await using var transaction = await _unitOfWork.BeginTransactionAsync(cancellationToken);
        var result = await _userManager.CreateAsync(user, input.Password);
        if (!result.Succeeded)
        {
            return result;
        }

        _profileRepository.Add(new Profile
        {
            UserId = user.Id,
            FirstName = firstName,
            LastName = lastName
        });
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    // KRAV VG3 – kontrollera att serverns Identity-ID hör till ett aktivt konto. Sätt aktivitetsstatus och tidpunkt innan Identity sparar användaren.
    // TEKNIK CancellationToken – ThrowIfCancellationRequested kontrollerar avbrott innan Identity-anropet. De UserManager-metoder som används här tar inte emot en egen token.
    public async Task DeactivateAsync(string userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        // UserManager hämtar kontot via serverns Identity-ID. Inga CV-poster eller relationer tas bort.
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || !user.IsActive)
        {
            throw new KeyNotFoundException("Your active account could not be found.");
        }

        user.IsActive = false;
        user.DeactivatedAtUtc = DateTime.UtcNow;
        // UpdateSecurityStampAsync sparar hela den ändrade användaren i en operation via Identity.
        // Gamla sessioner blir också ogiltiga enligt den befintliga aktivitetskontrollen.
        var result = await _userManager.UpdateSecurityStampAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException("The account could not be deactivated. Please try again.");
        }
    }
}
