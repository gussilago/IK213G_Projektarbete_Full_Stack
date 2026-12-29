namespace CVSite.Business.DTOs;

// Business: Passes the education fields between the service and Web. The ID is used later for
// editing. The server decides which profile owns the entry. The editor, CV and export share the
// education fields without the owner's foreign key.
// Business: överför en utbildningsposts CV-fält mellan tjänst och Web. Id används vid framtida redigering; profiltillhörigheten fastställs på servern.
// G4c, G5, VG7: Utbildningsfält delas mellan editor, CV och export utan ägarens främmande nyckel.
public class EducationDto
{
    public int Id { get; set; }
    public string Institution { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
