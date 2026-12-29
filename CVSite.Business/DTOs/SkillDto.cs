namespace CVSite.Business.DTOs;

// Business: Passes the skill name and ID to the CV and forms. Business prepares the search value
// and Data stores it. The editor, CV and XML export share the name and ID.
// Business: överför kompetensens namn och ID till CV och formulär. Normaliserat sökvärde beräknas i Business och lagras i Data.
// G4c, G5, VG7: Namn och post-ID används i editorn, CV-sidan och XML-exporten.
public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
