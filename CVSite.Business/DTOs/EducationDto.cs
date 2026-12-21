namespace CVSite.Business.DTOs;

// Business: överför en utbildningsposts CV-fält mellan tjänst och Web. Id används vid framtida redigering; profiltillhörigheten fastställs på servern.
// KRAV G4c G5 VG7 – utbildningsfält delas mellan editor, CV och export utan ägarens främmande nyckel.
public class EducationDto
{
    public int Id { get; set; }
    public string Institution { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
