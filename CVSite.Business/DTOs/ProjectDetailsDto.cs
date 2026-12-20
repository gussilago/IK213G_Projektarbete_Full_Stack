namespace CVSite.Business.DTOs;

// Business: projektöversikt, tillåtna deltagare och en boolesk redigeringsrätt. CanEdit styr vyns knapp; Business måste även kontrollera ägarskap vid POST.
public class ProjectDetailsDto
{
    public ProjectSummaryDto Project { get; set; } = new();
    public bool CanEdit { get; set; }
    public List<ProfileSummaryDto> Participants { get; set; } = new();
}
