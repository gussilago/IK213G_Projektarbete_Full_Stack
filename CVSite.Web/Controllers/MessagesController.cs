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

// KRAV G11 G13 G14 VG4 – Authorize skyddar inkorgen. Send är öppen även för anonyma besökare.
// TEKNIK MVC – ModelState validerar formuläret, Business ansvarar för behörighet och POST/Redirect förhindrar dubbla inskick vid omladdning.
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

    // KRAV G13 – Identity-ID hämtas från sessionen, så klienten kan inte välja någon annans inkorg.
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

    // KRAV G11 – formulärmodellen trimmar texten före MVC:s vanliga validering. Business kontrollerar indata igen före sparandet.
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
            // KRAV G11 – ignorera anonymt namn och endast det fältets valideringsfel för inloggade.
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

        // KRAV G11 G6 G7 VG3 – även vid formulärfel kontrolleras mottagarens synlighet innan formuläret visas igen.
        var profile = await _profileService.GetDetailsAsync(input.RecipientProfileId, senderUserId, cancellationToken);
        if (profile == null)
        {
            return NotFound();
        }

        input.SenderName = profile.MessageSenderName;
        return View("Send", input);
    }

    // KRAV G13 – POST skyddas av globalt antiforgery-filter. Business verifierar mottagaren före ändringen.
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
            // ExecuteUpdateAsync utför SQL direkt och kan därför ge ett databasundantag från SQL Server.
            LogSaveError(exception);
            TempData["OperationStatus"] = "Error: The message could not be updated. Please try again.";
        }

        return RedirectToAction(nameof(Inbox));
    }

    // KRAV VG4 – separat GET visar meddelandet före bekräftelse. Saknad eller främmande post ger samma felrespons.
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

    // KRAV VG4 – POST anropar Business på nytt, oberoende av om bekräftelsevyn tidigare öppnats.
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

    // Logga feltypen utan att ta med meddelandeinnehåll eller personuppgifter från databasundantaget.
    private void LogSaveError(Exception exception)
    {
        _logger.LogError("A message operation could not be saved ({ExceptionType}).", exception.GetType().Name);
    }
}
