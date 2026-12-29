using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: Sends the signed-in user's CV as an XML file. Business prepares the content.
// Methods/Teknik: MVC and Identity. We get the user ID from the sign-in.
// Web: Skickar den inloggade användarens CV som en XML-fil. Business tar fram innehållet.
// Teknik: MVC och Identity. Vi hämtar användarens ID från inloggningen.
// VG7: Export av det egna CV:t.
[Authorize]
public class ExportController : Controller
{
    private readonly IProfileExportService _exportService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ExportController(IProfileExportService exportService, UserManager<ApplicationUser> userManager)
    {
        _exportService = exportService;
        _userManager = userManager;
    }

    // Exports the user's own profile. The ID comes from Identity, never the URL or form. NoStore
    // keeps the personal download out of HTTP caches.
    // VG7: Användarens egen profil exporteras. Id:t hämtas från Identity i stället för en route- eller formulärparameter.
    // NoStore hindrar att den personliga nedladdningen lagras i HTTP-cache.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ProfileXml(CancellationToken cancellationToken)
    {
        var userId = _userManager.GetUserId(User)!;
        try
        {
            var export = await _exportService.CreateExportAsync(userId, cancellationToken);
            // Methods/Teknik: File uses the content type and file name to send XML as a download
            // through MVC.
            // TEKNIK File – innehållstyp och filnamn gör att MVC skickar XML som en nedladdningsbar fil.
            return File(_exportService.Serialize(export), "application/xml", "profile.xml");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
