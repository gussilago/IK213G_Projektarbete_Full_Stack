namespace CVSite.Business.DTOs;

// Business: de gemensamma projektfälten för startsida, katalog, CV och export. Medlemsrelationerna behövs först i detaljvyn.
public class ProjectSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
