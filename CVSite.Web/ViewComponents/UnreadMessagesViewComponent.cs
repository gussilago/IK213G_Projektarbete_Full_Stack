using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.ViewComponents;

// KRAV G14 – ViewComponent återanvänds i den gemensamma navigeringen och hämtar bara den inloggades räknare.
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
                // KRAV G14 – ett räknarfel ska inte hindra övriga sidan från att visas. Logga feltypen utan privata data.
                _logger.LogWarning("The unread message count could not be loaded ({ExceptionType}).", exception.GetType().Name);
            }
        }

        return View(count);
    }
}
