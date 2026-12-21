using Microsoft.AspNetCore.Identity;

namespace CVSite.Data.Entities;

// Data: IdentityUser ärver standarduppgifterna för autentisering, inklusive lösenordshash och säkerhetsstämpel.
// IsActive och DeactivatedAtUtc stödjer VG3: behåll kontot och relationerna när det avaktiveras.
// KRAV G2 G3 VG3 – Identity hanterar inloggning och lösenord. IsActive ger kontoavaktivering, så profilens historik finns kvar.
public class ApplicationUser : IdentityUser
{
    public bool IsActive { get; set; } = true;
    public DateTime? DeactivatedAtUtc { get; set; }
    public virtual Profile? Profile { get; set; }
}
