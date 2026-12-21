namespace CVSite.Business.DTOs;

// Business: överför kompetensens namn och ID till CV och formulär. Normaliserat sökvärde beräknas i Business och lagras i Data.
// KRAV G4c G5 VG7 – namn och post-ID används i editorn, CV-sidan och XML-exporten.
public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
