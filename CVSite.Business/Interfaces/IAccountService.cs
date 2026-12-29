using CVSite.Business.DTOs;
using Microsoft.AspNetCore.Identity;

namespace CVSite.Business.Interfaces;

// Business: Defines account actions. Identity handles passwords. AccountService works with
// Identity and the profile repository to keep the account and CV profile together.
// Business: kontrakt för kontoåtgärder. Identity hanterar lösenord och AccountService samordnar kontot med CV-profilen.
// G3, VG3: Kontooperationer går genom Identity och profilrepositoryt.
public interface IAccountService
{
    // Creates the account and private profile together and returns IdentityResult.
    // G3: Skapar konto och privat profil atomärt, returnerar IdentityResult.
    Task<IdentityResult> RegisterAsync(RegistrationInputDto input, CancellationToken cancellationToken = default);

    // Deactivates the account while keeping it. Receives the user ID from the server.
    // VG3: Bevarar kontot men avaktiverar det; får serverns användar-ID.
    Task DeactivateAsync(string userId, CancellationToken cancellationToken = default);
}
