namespace CVSite.Business.DTOs;

// Business: tillåtna person- och synlighetsfält vid redigering. Användar-ID härleds från serverns identitet i stället för formulärdata.
// KRAV G4b G6 – begränsa ändringen till det som användaren får redigera. Varken ProfileId, UserId eller kontoaktivitet tas emot.
public class ProfileEditDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrivate { get; set; } = true;
}
