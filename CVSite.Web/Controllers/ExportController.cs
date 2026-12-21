using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: endast ägarens egen profil kan exporteras. Business skapar och serialiserar den begränsade DTO:n.
// KRAV VG7 – skyddat HTTP-flöde för XML-export med serverns Identity-ID.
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

    // KRAV VG7 – användarens egen profil exporteras. Id:t hämtas från Identity i stället för en route- eller formulärparameter.
    // NoStore hindrar att den personliga nedladdningen lagras i HTTP-cache.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> ProfileXml()
    {
        var userId = _userManager.GetUserId(User)!;
        try
        {
            var export = await _exportService.CreateExportAsync(userId);
            // TEKNIK File – innehållstyp och filnamn gör att MVC skickar XML som en nedladdningsbar fil.
            return File(_exportService.Serialize(export), "application/xml", "profile.xml");
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
