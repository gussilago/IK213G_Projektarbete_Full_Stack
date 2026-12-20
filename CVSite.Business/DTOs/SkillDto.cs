namespace CVSite.Business.DTOs;

// Business: överför kompetensens namn och ID till CV och formulär. Normaliserat sökvärde beräknas i Business och lagras i Data.
public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
