namespace CVSite.Business.DTOs;

// Business: Passes the experience fields without exposing the EF profile link or foreign key. The
// editor, CV and export share the work experience, including optional dates.
// Business: överför en erfarenhets CV-fält utan att exponera EF:s profilnavigation eller främmande nyckel.
// G4c, G5, VG7: Arbetslivserfarenhet med valfria datum delas mellan editor, CV och export.
public class ExperienceDto
{
    public int Id { get; set; }
    public string Employer { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
