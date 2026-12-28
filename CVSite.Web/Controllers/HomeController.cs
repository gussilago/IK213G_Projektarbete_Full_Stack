using System.Diagnostics;
using CVSite.Business.Interfaces;
using CVSite.Business.Services;
using CVSite.Business.DTOs;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: hanterar startsidan (G1) och den gemensamma felvyn. Controllern lämnar en ViewModel till Razor;
// framtida IHomeService tillhandahåller profilurval och senaste projekt.
public class HomeController : Controller
{
    private readonly IWebHostEnvironment _environment;
    private readonly IHomeService _homeService;

    public HomeController(IWebHostEnvironment environment, IHomeService homeService)
    {
        _environment = environment;
        _homeService = homeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(bool preview = false)
    {
        // TODO G1: Injicera IHomeService och anropa GetPublicProfilesAsync samt GetLatestProjectAsync; fyll HomeViewModel och returnera vyn. Urvalet ska alltid vara aktivt och offentligt.
        // När tjänsterna ännu inte är anslutna visas tomma modeller eller uttrycklig Development-förhandsvisning.
        var model = new HomeViewModel();

        model.Profiles = (List<ProfileSummaryDto>)await _homeService.GetPublicProfilesAsync(3);
        model.LatestProject = await _homeService.GetLatestProjectAsync();

        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Public CVs and projects will appear here when the directory is connected."))
        {
            model.Profiles = DevelopmentPreviewData.Profiles();
            model.LatestProject = DevelopmentPreviewData.Projects()[0];
        }

        return View(model);
    }

    // Felvyn är skrivskyddad och måste även kunna visas efter en avvisad POST.
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        // Välj rätt felstatus och begärans spårnings-ID. Layouten får ett begripligt fel utan att läcka tekniska undantagsdetaljer.
        return View(new ErrorViewModel
        {
            StatusCode = Response.StatusCode >= 400 ? Response.StatusCode : StatusCodes.Status500InternalServerError,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
