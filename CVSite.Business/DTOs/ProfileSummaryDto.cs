namespace CVSite.Business.DTOs;

// Business: liten visningsmodell för profilkort och sökresultat, där tjänsten redan har kontrollerat synlighet. Innehåller inga autentiseringsuppgifter.
public class ProfileSummaryDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsPrivate { get; set; }
}
