using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: ett unikt besök på en CV-profil (VG1, VG2). VisitorKey är en servergenererad identifierare.
// Samma besökare ska kunna räknas en gång per profil; indexet upprätthåller den regeln även vid samtidiga anrop.
// KRAV VG1 VG2 – en rad per unik kombination av profil och besökare. FirstVisitedAtUtc visar när denna nyckel registrerades första gången.
public class ProfileVisit
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(150)]
    public string VisitorKey { get; set; } = string.Empty;

    public DateTime FirstVisitedAtUtc { get; set; } = DateTime.UtcNow;
    public virtual Profile Profile { get; set; } = null!;
}
