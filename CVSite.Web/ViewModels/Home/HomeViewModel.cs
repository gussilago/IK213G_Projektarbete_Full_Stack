using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Home;

// Web: HomeController fills it with the DTOs the home page needs, without using database entities
// in the view.
// Web: tilldelas av HomeController och samlar de DTO:er som startsidan behöver, oberoende av databasentiteter.
public class HomeViewModel
{
    public List<ProfileSummaryDto> Profiles { get; set; } = new();
    public ProjectSummaryDto? LatestProject { get; set; }
}
