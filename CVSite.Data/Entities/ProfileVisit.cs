using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: ett unikt besök på en CV-profil (VG1, VG2). VisitorKey är en servergenererad identifierare.
// Samma besökare ska kunna räknas en gång per profil; indexet upprätthåller den regeln även vid samtidiga anrop.
public class ProfileVisit
{
    public int Id { get; set; }
    public int ProfileId { get; set; }

    [Required, StringLength(150)]
    public string VisitorKey { get; set; } = string.Empty;

    public DateTime FirstVisitedAtUtc { get; set; } = DateTime.UtcNow;
    public Profile Profile { get; set; } = null!;
}
