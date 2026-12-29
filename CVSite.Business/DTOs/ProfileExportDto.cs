namespace CVSite.Business.DTOs;

// The DTO properties decide exactly what goes in the XML file. We only add fields we want to
// export. The Identity account is never included.
// VG7: DTO:ns egenskaper bestämmer exakt vad som hamnar i XML-filen.
// Teknik: Vi lägger bara de fält som ska exporteras i den här DTO:n. Identity-kontot ingår aldrig.
public class ProfileExportDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? ContactEmail { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsPrivate { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public List<EducationDto> Education { get; set; } = new();
    public List<ExperienceDto> Experiences { get; set; } = new();
    public List<ProjectSummaryDto> ParticipatedProjects { get; set; } = new();
    public ProfileImageDto? ProfileImage { get; set; }

    // We fetch created projects separately because creating and joining a project are two
    // different relationships.
    // VG7: Skapade projekt hämtas separat eftersom skaparskap och deltagande är två relationer.
    public List<ProjectSummaryDto> CreatedProjects { get; set; } = new();
}
