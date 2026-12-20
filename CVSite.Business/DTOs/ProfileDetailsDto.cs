namespace CVSite.Business.DTOs;

// Business: samlar godkänd profilinformation, CV-listor och projekt till detaljvyn (G5–G7). Endast tillgängliga uppgifter ska mappas hit; bilden hämtas separat.
public class ProfileDetailsDto
{
    public ProfileSummaryDto Profile { get; set; } = new();
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool HasProfileImage { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public List<EducationDto> Education { get; set; } = new();
    public List<ExperienceDto> Experiences { get; set; } = new();
    public List<ProjectSummaryDto> Projects { get; set; } = new();
}
