namespace CVSite.Business.DTOs;

// Business: Holds registration fields Web has checked. The password only goes to Identity's
// UserManager, which checks and hashes it.
// Business: registreringsvärden som Web redan har validerat. Lösenordet skickas bara till Identitys UserManager, som validerar och hashar det.
public class RegistrationInputDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}
