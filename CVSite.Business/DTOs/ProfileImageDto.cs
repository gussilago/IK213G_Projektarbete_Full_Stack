namespace CVSite.Business.DTOs;

// Business: överför bildens faktiska bytes och innehållstyp efter kontroll. Tjänsten validerar innehåll och behörighet vid uppladdning respektive hämtning.
// KRAV G4d G5 G6 G7 – bär filens bytes från uppladdningen till Business för validering och från Business till ett behörigt HTTP-filsvar.
public class ProfileImageDto
{
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    public string ContentType { get; set; } = string.Empty;
}
