using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: skyddad endpoint för ägarens XML-export (VG7). Tjänsten ansvarar för urval och serialisering; controllern ska returnera filen.
[Authorize]
public class ExportController : Controller
{
    [HttpGet]
    public IActionResult ProfileXml()
    {
        // TODO VG7: Hämta serverns autentiserade userId med UserManager. Anropa IProfileExportService.CreateExportAsync och Serialize; returnera File med application/xml och filnamn. Exportera aldrig Identity-entiteter.
        return StatusCode(StatusCodes.Status501NotImplemented, "Profile export is not available yet.");
    }
}
