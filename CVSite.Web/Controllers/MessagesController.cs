using System.ComponentModel.DataAnnotations;
using CVSite.Data.Entities;
using CVSite.Web.Models;
using CVSite.Web.ViewModels.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Web.Controllers;

// Web: tar emot meddelandeanrop och förbereder inkorg, lässtatus och bekräftelse. IMessageService ska kontrollera mottagaren.
// Authorize skyddar inkorgen, medan Send har AllowAnonymous för G11.
[Authorize]
public class MessagesController : Controller
{
    private readonly IWebHostEnvironment _environment;
    private readonly UserManager<ApplicationUser> _userManager;

    public MessagesController(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager)
    {
        _environment = environment;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Inbox(bool preview = false)
    {
        // TODO G13: Hämta userId med UserManager från servern, anropa IMessageService.GetInboxAsync och fyll InboxViewModel. Vid preview används endast fiktiva poster.
        var model = new InboxViewModel();
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "The inbox is not connected yet."))
        {
            model.Messages = DevelopmentPreviewData.Messages();
        }
        return View(model);
    }

    [AllowAnonymous, HttpPost]
    public IActionResult Send(SendMessageInputModel input)
    {
        // G11: avsändarens identitet kommer från serverns autentisering. Namnet från formuläret får bara användas vid anonymt meddelande.
        if (User.Identity?.IsAuthenticated == true)
        {
            var senderUserId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(senderUserId))
            {
                return Forbid();
            }

            // Ignorera det anonyma fältet och dess eventuella modellfel för inloggade.
            // MVC kan binda fältet med eller utan parameterns prefix, därför tas båda nycklar bort.
            input.AnonymousSenderName = null;
            ModelState.Remove(nameof(input.AnonymousSenderName));
            ModelState.Remove($"input.{nameof(input.AnonymousSenderName)}");
        }
        else if (string.IsNullOrWhiteSpace(input.AnonymousSenderName))
        {
            ModelState.AddModelError(nameof(input.AnonymousSenderName), "Your name is required when sending a message anonymously.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        // TODO G11: Mappa input till SendMessageDto, skicka serverns userId eller null till IMessageService.SendAsync.
        // Tjänsten kontrollerar mottagare, validerar avsändare och sparar. Redirecta till tillåten CV-sida vid framgång.
        return StatusCode(StatusCodes.Status501NotImplemented, "Sending messages is not available yet.");
    }

    [HttpPost]
    public IActionResult MarkAsRead([Range(1, int.MaxValue)] int id)
    {
        // TODO G13: Validera ModelState och positivt ID, hämta serverns userId, anropa IMessageService.MarkAsReadAsync. Tjänsten kontrollerar mottagare och sparar. Vid framgång omdirigeras till Inbox.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, "Updating messages is not available yet.");
    }

    [HttpGet]
    public IActionResult Delete(int? id, bool preview = false)
    {
        // TODO VG4: Denna GET skyddas av Authorize på controllern. Kräv ett positivt ID och hämta serverns autentiserade userId.
        // Anropa IMessageService.GetReceivedMessageAsync(userId, messageId) för en enda post. Vid null returneras NotFound.
        // Meddelande-ID:t i URL utgör inget bevis på att mottagaren äger posten.
        var model = new DeleteMessageViewModel { MessageId = id };
        if (DevelopmentPreviewData.Prepare(_environment, preview, ViewData, "Message deletion is not available yet."))
        {
            model.Message = DevelopmentPreviewData.Messages().FirstOrDefault(message => message.Id == id);
        }
        return View(model);
    }

    [HttpPost]
    public IActionResult Delete([Range(1, int.MaxValue)] int id)
    {
        // TODO VG4: Validera ID, hämta autentiserat userId och anropa IMessageService.DeleteAsync efter bekräftad POST.
        // Tjänsten måste kontrollera mottagarens ägarskap på nytt oberoende av GET-vyn; inskickat ID är inget behörighetsbevis.
        // Efter lyckat sparande omdirigeras till Inbox.
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        return StatusCode(StatusCodes.Status501NotImplemented, "Deleting messages is not available yet.");
    }
}
