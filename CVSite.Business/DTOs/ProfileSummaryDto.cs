namespace CVSite.Business.DTOs;

// Business: liten visningsmodell för profilkort och sökresultat, där tjänsten redan har kontrollerat synlighet. Innehåller inga autentiseringsuppgifter.
// KRAV G1 G5 G6 G7 G10 G12 – gemensamma profilfält för godkända översikter och CV-sidan.
public class ProfileSummaryDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsPrivate { get; set; }
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
}
