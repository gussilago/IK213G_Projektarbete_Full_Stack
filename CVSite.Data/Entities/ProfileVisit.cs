using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: One visit per profile and visitor. VisitorKey comes from the server. An index keeps visits
// unique even when requests arrive together. FirstVisitedAtUtc shows when the key was first saved.
// Data: ett unikt besök på en CV-profil (VG1, VG2). VisitorKey är en servergenererad identifierare.
// Samma besökare ska kunna räknas en gång per profil; indexet upprätthåller den regeln även vid samtidiga anrop.
// VG1, VG2: En rad per unik kombination av profil och besökare. FirstVisitedAtUtc visar när denna nyckel registrerades första gången.
public class ProfileVisit
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(150)]
    public string VisitorKey { get; set; } = string.Empty;

    public DateTime FirstVisitedAtUtc { get; set; } = DateTime.UtcNow;
    public virtual Profile Profile { get; set; } = null!;
}
