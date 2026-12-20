using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Profile;

// Web: CV-detaljsidans godkända DTO, redigeringsläge och eventuell besöksstatistik. Business styr åtkomst; CanEdit är bara presentation.
public class ProfileDetailsViewModel
{
    public ProfileDetailsDto Profile { get; set; } = new();
    public bool CanEdit { get; set; }

    // Null visas som att statistik ännu inte finns. Endast ägaren får se statistiken.
    public int? VisitorCount { get; set; }
}
