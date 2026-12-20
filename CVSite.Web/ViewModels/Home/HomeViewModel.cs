using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Home;

// Web: tilldelas av HomeController och samlar de DTO:er som startsidan behöver, oberoende av databasentiteter.
public class HomeViewModel
{
    public List<ProfileSummaryDto> Profiles { get; set; } = new();
    public ProjectSummaryDto? LatestProject { get; set; }
}
