using System.Diagnostics;
using CVSite.Business.Interfaces;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: Gets the home page's CV cards and latest project from Business. The home page only shows
// active public profiles.
// Methods/Teknik: MVC, ViewModels and Dependency Injection.
// Web: Hämtar startsidans CV-kort och senaste projekt via Business.
// Teknik: MVC, ViewModels och Dependency Injection.
// G1, G6: Startsidan visar bara offentliga, aktiva profiler.
public class HomeController : Controller
{
    private readonly IHomeService _homeService;

    public HomeController(IHomeService homeService)
    {
        _homeService = homeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        // Ask for the same three public profiles for every visitor.
        // G1, G6: Samma tre offentliga profiler efterfrågas för alla besökare.
        var model = new HomeViewModel
        {
            Profiles = (await _homeService.GetPublicProfilesAsync(3, cancellationToken)).ToList(),
            LatestProject = await _homeService.GetLatestProjectAsync(cancellationToken)
        };
        return View(model);
    }

    // The error page only reads data and must also work after a rejected POST.
    // Felvyn är skrivskyddad och måste även kunna visas efter en avvisad POST.
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        // Use the right error code and request tracking ID. Show a clear message without exposing
        // exception details.
        // Välj rätt felstatus och begärans spårnings-ID. Layouten får ett begripligt fel utan att läcka tekniska undantagsdetaljer.
        return View(new ErrorViewModel
        {
            StatusCode = Response.StatusCode >= 400 ? Response.StatusCode : StatusCodes.Status500InternalServerError,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
