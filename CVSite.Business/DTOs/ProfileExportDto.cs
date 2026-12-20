namespace CVSite.Business.DTOs;

// Business: avgränsar de fält XmlSerializer får exportera i VG7. Endast CV-uppgifter och egna skapade projekt finns med; Identitys säkerhetsfält ingår aldrig.
public class ProfileExportDto
{
    // Endast uttryckligen tillåtna CV-uppgifter och egna skapade projekt ingår i XML-modellen.
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrivate { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public List<EducationDto> Education { get; set; } = new();
    public List<ExperienceDto> Experiences { get; set; } = new();
    public List<ProjectSummaryDto> CreatedProjects { get; set; } = new();
}
