namespace CVSite.Business.DTOs;

// Business: tillåtna fält för skapande och redigering av projekt (G8, G9). Hämta skaparens ID från serveridentiteten.
public class ProjectInputDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
