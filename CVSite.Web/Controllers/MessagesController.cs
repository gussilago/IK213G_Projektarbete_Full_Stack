using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Web.ViewModels.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Web.Controllers;

// Web: Handles the message form and shows the inbox. Business checks the recipient and access.
// Methods/Teknik: MVC, Identity and ModelState. Redirect after a successful POST so a reload does
// not send the form again.
// Web: Tar emot meddelandeformulär och visar inkorgen. Business kontrollerar mottagare och behörighet.
// Teknik: MVC, Identity och ModelState. Vi omdirigerar efter en lyckad POST så att omladdning inte skickar formuläret igen.
// G11, G13, VG4: Skicka, läsa och ta bort meddelanden.
[Authorize]
public class MessagesController : Controller
{
    private readonly IMessageService _messageService;
    private readonly IProfileService _profileService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageService messageService, IProfileService profileService,
        UserManager<ApplicationUser> userManager, ILogger<MessagesController> logger)
    {
        _messageService = messageService;
        _profileService = profileService;
        _userManager = userManager;
        _logger = logger;
    }

    // The Identity ID comes from the signed-in session. The client cannot choose someone else's
    // inbox.
    // G13: Identity-ID hämtas från sessionen, så klienten kan inte välja någon annans inkorg.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Inbox(CancellationToken cancellationToken)
    {
        try
        {
            var messages = await _messageService.GetInboxAsync(_userManager.GetUserId(User)!, cancellationToken);
            return View(new InboxViewModel { Messages = messages.ToList() });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // The model trims the form text before MVC checks it. Business checks the input again before
    // saving.
    // G11: Formulärmodellen trimmar texten före MVC:s vanliga validering. Business kontrollerar indata igen före sparandet.
    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Send(SendMessageInputModel input, CancellationToken cancellationToken)
    {
        var senderUserId = _userManager.GetUserId(User);
        if (User.Identity?.IsAuthenticated == true && senderUserId == null)
        {
            return Forbid();
        }

        if (senderUserId != null)
        {
            // For signed-in users, ignore the anonymous name and errors for that field only. MVC
            // can bind it with or without the parameter prefix. Keep all other errors.
            // G11: Ignorera anonymt namn och endast det fältets valideringsfel för inloggade.
            // MVC kan binda fältet med eller utan parameterns prefix. Övriga modellfel bevaras.
            input.AnonymousSenderName = null;
            ModelState.Remove(nameof(input.AnonymousSenderName));
            ModelState.Remove($"input.{nameof(input.AnonymousSenderName)}");
        }
        else if (string.IsNullOrWhiteSpace(input.AnonymousSenderName))
        {
            ModelState.AddModelError(nameof(input.AnonymousSenderName), "Your name is required when sending a message anonymously.");
        }

        if (input.RecipientProfileId <= 0)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _messageService.SendAsync(new SendMessageDto
                {
                    RecipientProfileId = input.RecipientProfileId,
                    AnonymousSenderName = input.AnonymousSenderName,
                    Content = input.Content
                }, senderUserId, cancellationToken);

                TempData["OperationStatus"] = "Success: Your message has been sent.";
                return RedirectToAction("Details", "Profile", new { id = input.RecipientProfileId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ValidationException exception)
            {
                ModelState.AddModelError(string.Empty, exception.Message);
            }
            catch (DbUpdateException exception)
            {
                LogSaveError(exception);
                ModelState.AddModelError(string.Empty, "The message could not be sent. Please try again.");
            }
        }

        // Check that the recipient is visible before showing the form again, even if the form has
        // errors.
        // G11, G6, G7, VG3: Även vid formulärfel kontrolleras mottagarens synlighet innan formuläret visas igen.
        var profile = await _profileService.GetDetailsAsync(input.RecipientProfileId, senderUserId, cancellationToken);
        if (profile == null)
        {
            return NotFound();
        }

        input.SenderName = profile.MessageSenderName;
        return View("Send", input);
    }

    // The global antiforgery filter protects POST. Business checks the recipient before making
    // changes.
    // G13: POST skyddas av globalt antiforgery-filter. Business verifierar mottagaren före ändringen.
    [HttpPost]
    public async Task<IActionResult> MarkAsRead([Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        try
        {
            await _messageService.MarkAsReadAsync(_userManager.GetUserId(User)!, id, cancellationToken);
            TempData["OperationStatus"] = "Success: The message has been marked as read.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbException exception)
        {
            // ExecuteUpdateAsync runs SQL directly and can raise a SQL Server database error.
            // ExecuteUpdateAsync utför SQL direkt och kan därför ge ett databasundantag från SQL Server.
            LogSaveError(exception);
            TempData["OperationStatus"] = "Error: The message could not be updated. Please try again.";
        }

        return RedirectToAction(nameof(Inbox));
    }

    // A separate GET shows the message before confirmation. Missing messages and messages owned by
    // someone else give the same response.
    // VG4: Separat GET visar meddelandet före bekräftelse. Saknad eller främmande post ger samma felrespons.
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Delete(int? id, CancellationToken cancellationToken)
    {
        if (!id.HasValue || id.Value <= 0)
        {
            return NotFound();
        }

        var message = await _messageService.GetReceivedMessageAsync(_userManager.GetUserId(User)!, id.Value, cancellationToken);
        if (message == null)
        {
            return NotFound();
        }

        return View(new DeleteMessageViewModel { MessageId = message.Id, Message = message });
    }

    // POST calls Business again even if the confirmation page was never opened.
    // VG4: POST anropar Business på nytt, oberoende av om bekräftelsevyn tidigare öppnats.
    [HttpPost]
    public async Task<IActionResult> Delete([Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        try
        {
            await _messageService.DeleteAsync(_userManager.GetUserId(User)!, id, cancellationToken);
            TempData["OperationStatus"] = "Success: The message has been deleted.";
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (DbUpdateException exception)
        {
            LogSaveError(exception);
            TempData["OperationStatus"] = "Error: The message could not be deleted. Please try again.";
        }

        return RedirectToAction(nameof(Inbox));
    }

    // Log the type of error without including message text or personal data from the database
    // exception.
    // Logga feltypen utan att ta med meddelandeinnehåll eller personuppgifter från databasundantaget.
    private void LogSaveError(Exception exception)
    {
        _logger.LogError("A message operation could not be saved ({ExceptionType}).", exception.GetType().Name);
    }
}
