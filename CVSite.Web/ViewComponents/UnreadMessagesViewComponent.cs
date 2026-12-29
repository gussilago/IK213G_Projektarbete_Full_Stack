using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.ViewComponents;

// Web: Shows the signed-in user's unread message count in the menu.
// Methods/Teknik: A ViewComponent lets the layout reuse the same count across pages.
// Web: Visar den inloggade användarens antal olästa meddelanden i menyn.
// Teknik: En ViewComponent gör att samma räknare kan användas i layouten.
// G14: Räknaren följer med mellan sidorna.
public class UnreadMessagesViewComponent : ViewComponent
{
    private readonly IMessageService _messageService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UnreadMessagesViewComponent> _logger;

    public UnreadMessagesViewComponent(IMessageService messageService, UserManager<ApplicationUser> userManager,
        ILogger<UnreadMessagesViewComponent> logger)
    {
        _messageService = messageService;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = _userManager.GetUserId(HttpContext.User);
        if (userId == null)
        {
            return Content(string.Empty);
        }

        int? count = null;
        // The database might be down when the shared error page is shown. Another query could
        // cause a second error.
        // Vid gemensam felvy kan databasen vara otillgänglig. En ny fråga skulle kunna orsaka ytterligare fel.
        if (HttpContext.Response.StatusCode < 400 &&
            !(RouteData.Values["controller"]?.ToString() == "Home" && RouteData.Values["action"]?.ToString() == "Error"))
        {
            try
            {
                count = await _messageService.CountUnreadAsync(userId, HttpContext.RequestAborted);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                // An error in the count should still let the page load. Log the error type without
                // private data.
                // G14: Ett räknarfel ska inte hindra övriga sidan från att visas. Logga feltypen utan privata data.
                _logger.LogWarning("The unread message count could not be loaded ({ExceptionType}).", exception.GetType().Name);
            }
        }

        return View(count);
    }
}
