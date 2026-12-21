using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: valfri profilbild för G4d och G5. ProfileId är både primär och främmande nyckel,
// vilket begränsar varje profil till en bild. Bildens byte-array lagras separat så CV-frågor slipper läsa stora filer.
// KRAV G4d G5 G6 G7 – separat bildrad används så att bildens bytes hämtas först när Business har godkänt åtkomst.
public class ProfileImage
{
    [Key]
    public int ProfileId { get; set; }

    [Required]
    public byte[] ImageData { get; set; } = Array.Empty<byte>();

    [Required, StringLength(100)]
    public string ContentType { get; set; } = string.Empty;

    public virtual Profile Profile { get; set; } = null!;
}
