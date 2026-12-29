using CVSite.Business.Interfaces;
using CVSite.Web.ViewModels.Search;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: Gets the search values and sends the results to the view. Supports names, skills and
// similar profiles.
// Methods/Teknik: MVC and Data Annotations. GET puts the search values in the URL.
// Web: Tar emot sökvärden och skickar träffarna till vyn.
// Teknik: MVC och Data Annotations. GET gör att sökvärdena syns i adressen.
// G12, VG5, VG6: Namn, kompetenser och liknande profiler.
public class SearchController : Controller
{
    private readonly ISearchService _searchService;

    public SearchController(ISearchService searchService)
    {
        _searchService = searchService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? name, string? skill, CancellationToken cancellationToken)
    {
        // Check the model and use the visitor's sign-in status to decide what they can see.
        // G12, VG6: Validera modellen och härled synlighetsnivån från besökarens inloggning.
        var model = new SearchViewModel { Name = name, Skill = skill };
        if (TryValidateModel(model))
        {
            var isAuthenticated = User.Identity?.IsAuthenticated == true;
            var results = await _searchService.SearchAsync(model.Name, model.Skill, isAuthenticated, cancellationToken);
            model.Results = results.ToList();
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Similar(int? id, CancellationToken cancellationToken)
    {
        // Use the same visibility rules for the starting profile and its possible matches.
        // VG5: Samma synlighetsregler gäller både profilen som jämförs och möjliga träffar.
        if (id is null or <= 0)
        {
            return NotFound();
        }

        ViewData["Title"] = "Similar profiles";
        ViewData["IsSimilarSearch"] = true;
        var model = new SearchViewModel();
        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var match = await _searchService.FindSimilarAsync(id.Value, isAuthenticated, cancellationToken);
        if (match is not null)
        {
            model.Results.Add(match);
        }

        return View("Index", model);
    }
}
