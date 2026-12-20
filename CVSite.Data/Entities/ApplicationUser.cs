using Microsoft.AspNetCore.Identity;

namespace CVSite.Data.Entities;

// Data: IdentityUser ärver standarduppgifterna för autentisering, inklusive lösenordshash och säkerhetsstämpel.
// IsActive och DeactivatedAtUtc stödjer VG3: behåll kontot och relationerna när det avaktiveras.
public class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
    public DateTime? DeactivatedAtUtc { get; set; }
    public Profile? Profile { get; set; }
}
