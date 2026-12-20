namespace CVSite.Business.DTOs;

// Business: överför en utbildningsposts CV-fält mellan tjänst och Web. Id används vid framtida redigering; profiltillhörigheten fastställs på servern.
public class EducationDto
{
    public int Id { get; set; }
    public string Institution { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
