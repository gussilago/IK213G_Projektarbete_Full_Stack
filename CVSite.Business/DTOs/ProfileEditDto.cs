namespace CVSite.Business.DTOs;

// Business: Holds the personal and visibility fields the user can edit. The server gets the user
// ID from the signed-in user. The form does not accept ProfileId, UserId or account status.
// Business: tillåtna person- och synlighetsfält vid redigering. Användar-ID härleds från serverns identitet i stället för formulärdata.
// G4b, G6: Begränsa ändringen till det som användaren får redigera. Varken ProfileId, UserId eller kontoaktivitet tas emot.
public class ProfileEditDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrivate { get; set; } = true;
}
