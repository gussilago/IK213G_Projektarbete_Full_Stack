using CVSite.Business.Interfaces;
using CVSite.Business.Services;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Search;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: GET-formulär och resultatvyer för namn-, kompetens- och likhetssökning. ISearchService ska utföra sökningen och filtrera synliga profiler.
public class SearchController : Controller
{
    private readonly IWebHostEnvironment _environment;
    private readonly ISearchService _searchService;

    public SearchController(IWebHostEnvironment environment, ISearchService searchService)
    {
        _environment = environment;
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? name, string? skill, bool preview = false, CancellationToken cancellationToken = default)
    {
        // TODO G12/VG6: Validera SearchViewModel, låt serverns autentisering ange synlighetsnivå och anropa ISearchService.SearchAsync med namn och kompetens. Återvisa fel utan sökning när valideringen misslyckas.
        var model = new SearchViewModel { Name = name, Skill = skill };
        var isValid = TryValidateModel(model);

        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Search is not connected. No database search is performed."))
        {
            model.Results = DevelopmentPreviewData.Profiles();
            return View(model);
        }

        if (isValid)
        {
            var isAuthenticated = User.Identity?.IsAuthenticated == true;
            var results = await _searchService.SearchAsync(model.Name, model.Skill, isAuthenticated, cancellationToken);
            model.Results = results.ToList();  
        }

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> Similar(int? id, bool preview = false, CancellationToken cancellationToken = default)
    {
        // TODO VG5: Validera profil-ID, härled autentisering från servern och anropa ISearchService.FindSimilarAsync. Tjänsten kontrollerar synlighet och matchar en annan relevant profil. Fyll sökvyn med det tillåtna resultatet.
        ViewData["Title"] = "Similar profiles";
        var model = new SearchViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Similar-profile matching is not connected yet."))
        {
            model.Results = DevelopmentPreviewData.Profiles().Where(profile => profile.Id != id).ToList();
            return View("Index", model);
        }

        if (id is null or <=0)
        {
            return NotFound();
        }

        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var match = await _searchService.FindSimilarAsync(id.Value, isAuthenticated, cancellationToken);
        if (match is not null)
        {
            model.Results.Add(match);
        }

        return View("Index", model);
    }
}
