namespace CVSite.Business.DTOs;

// Business: överför en erfarenhets CV-fält utan att exponera EF:s profilnavigation eller främmande nyckel.
public class ExperienceDto
{
    public int Id { get; set; }
    public string Employer { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
