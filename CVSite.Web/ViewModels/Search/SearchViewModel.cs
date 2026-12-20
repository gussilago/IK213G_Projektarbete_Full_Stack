using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Search;

// Web: filtreringsvärden och resultat för sökvyn. Data Annotations validerar textlängd; tjänsten filtrerar i SQL och avgör vilka profiler som får visas.
public class SearchViewModel
{
    [StringLength(200)]
    public string? Name { get; set; }

    [StringLength(100)]
    public string? Skill { get; set; }

    public List<ProfileSummaryDto> Results { get; set; } = new();
}
