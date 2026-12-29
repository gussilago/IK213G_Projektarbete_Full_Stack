namespace CVSite.Business.DTOs;

// Business: Holds shared fields for profile cards, search results and the CV page. The service has
// already checked visibility. The DTO holds no sign-in details.
// Business: liten visningsmodell för profilkort och sökresultat, där tjänsten redan har kontrollerat synlighet. Innehåller inga autentiseringsuppgifter.
// G1, G5, G6, G7, G10, G12: Gemensamma profilfält för godkända översikter och CV-sidan.
public class ProfileSummaryDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsPrivate { get; set; }
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
}
