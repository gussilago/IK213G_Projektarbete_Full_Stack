namespace CVSite.Business.DTOs;

// Business: tillåtna person- och synlighetsfält vid redigering. Användar-ID härleds från serverns identitet i stället för formulärdata.
public class ProfileEditDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrivate { get; set; } = true;
}
