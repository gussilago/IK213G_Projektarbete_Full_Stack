using CVSite.Business.DTOs;
using Microsoft.AspNetCore.Identity;

namespace CVSite.Business.Interfaces;

// Business: kontrakt för kontoåtgärder. Identity hanterar lösenord och AccountService samordnar kontot med CV-profilen.
// KRAV G3 VG3 – kontooperationer går genom Identity och profilrepositoryt.
public interface IAccountService
{
    // G3: skapar konto och privat profil atomärt, returnerar IdentityResult.
    Task<IdentityResult> RegisterAsync(RegistrationInputDto input, CancellationToken cancellationToken = default);

    // VG3: bevarar kontot men avaktiverar det; får serverns användar-ID.
    Task DeactivateAsync(string userId, CancellationToken cancellationToken = default);
}
