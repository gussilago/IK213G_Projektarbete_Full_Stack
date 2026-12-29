namespace CVSite.Business.DTOs;

// Business: Brings together allowed profile details, CV lists and projects for the details page.
// Includes allowed contact fields and whether there is an image. The image is fetched separately.
// Business: samlar godkänd profilinformation, CV-listor och projekt till detaljvyn (G5–G7). Endast tillgängliga uppgifter ska mappas hit; bilden hämtas separat.
// G4c, G5, G6, G7, VG7: Gemensam visningsmodell för godkända kontaktfält, CV-listor, bildförekomst och projekt.
public class ProfileDetailsDto
{
    public ProfileSummaryDto Profile { get; set; } = new();
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool HasProfileImage { get; set; }
    // Business compares the Identity ID with the profile's UserId. Web uses the result to decide
    // which owner details to show.
    // VG2, VG7: Business jämför Identity-ID med profilens UserId och fyller flaggan. Den styr vilka ägaruppgifter Web får visa.
    public bool IsOwner { get; set; }
    // Gets the visitor's name for the message form from their active profile.
    // G11: Besökarens eget namn för meddelandeformuläret, hämtat från den aktiva profilen.
    public string? MessageSenderName { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public List<EducationDto> Education { get; set; } = new();
    public List<ExperienceDto> Experiences { get; set; } = new();
    public List<ProjectSummaryDto> Projects { get; set; } = new();
}
