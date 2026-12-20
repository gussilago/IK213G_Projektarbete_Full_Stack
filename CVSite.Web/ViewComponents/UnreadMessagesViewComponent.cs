using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.ViewComponents;

// Web: ViewComponent återanvänds i den inloggade navigeringen på varje sida (G14).
// Den kan senare hämta räknaren genom en Business-tjänst oberoende av aktuell controller.
public class UnreadMessagesViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        // TODO G14: Ändra till InvokeAsync, hämta serverns autentiserade userId och anropa IMessageService.CountUnreadAsync.
        // Skicka verkligt antal till Default-vyn. Vid felvyn undvik en ny databasfråga som kan orsaka sekundära fel.
        // På ordinarie sidor loggas läsfel och neutralt läge visas när räknaren inte kan hämtas.
        return View();
    }
}
