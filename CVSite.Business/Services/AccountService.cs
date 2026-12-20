using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CVSite.Business.Services;

// Business: samordnar Identitys konto och CV-profilens persistens. UserManager ansvarar för validering och hashning;
// repository lägger till profilen och IUnitOfWork sparar relationen. Samma transaktion behövs för båda.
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

    public Task DeactivateAsync(string userId, CancellationToken cancellationToken = default)
    {
        // TODO VG3: Hämta kontot via UserManager med serverns userId. Sätt IsActive=false och DeactivatedAtUtc.
        // Samordna Identitys statusändring och uppdatering av security stamp i en transaktion. Kontrollera varje IdentityResult
        // och avbryt med tydligt fel vid misslyckande. Behåll konto, profil och relationer. Web får logga ut först efter lyckat sparande.
        throw new NotImplementedException();
    }
}
