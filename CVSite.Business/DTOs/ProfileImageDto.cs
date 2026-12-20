namespace CVSite.Business.DTOs;

// Business: överför bildens faktiska bytes och innehållstyp efter kontroll. Tjänsten validerar innehåll och behörighet vid uppladdning respektive hämtning.
public class ProfileImageDto
{
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = string.Empty;
}
