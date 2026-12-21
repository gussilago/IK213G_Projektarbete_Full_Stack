using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// KRAV G11 G13 G14 VG4 VG3 – Business kontrollerar aktiva profiler och mottagarens ägarskap innan meddelanden sparas eller visas.
// TEKNIK async/await – SQL-anrop väntas in asynkront så att webbservern kan hantera andra begäranden under väntan.
// TEKNIK CancellationToken – MVC kopplar action-metodens token till RequestAborted. Den skickas vidare genom tjänsten till EF för avbrutna HTTP-begäranden.
public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IProfileRepository _profileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MessageService(IMessageRepository messageRepository, IProfileRepository profileRepository, IUnitOfWork unitOfWork)
    {
        _messageRepository = messageRepository;
        _profileRepository = profileRepository;
        _unitOfWork = unitOfWork;
    }

    // KRAV G11 G6 G7 VG3 – avsändaren hämtas från Identity-ID. Samma synlighetsregel som för CV används för mottagaren.
    public async Task SendAsync(SendMessageDto input, string? senderUserId, CancellationToken cancellationToken = default)
    {
        if (input.RecipientProfileId <= 0)
        {
            throw new ValidationException("Choose a valid recipient.");
        }

        Profile? senderProfile = null;
        string senderName;
        if (senderUserId != null)
        {
            senderProfile = await _profileRepository.GetActiveByUserIdAsync(senderUserId, cancellationToken);
            if (senderProfile == null)
            {
                throw new KeyNotFoundException("The active sender profile could not be found.");
            }

            // Inloggad avsändares namn och ID kommer från serverns profil, aldrig från formuläret.
            senderName = $"{senderProfile.FirstName} {senderProfile.LastName}";
        }
        else
        {
            senderName = RequiredText(input.AnonymousSenderName, 100, "Your name");
        }

        var recipientProfile = await _profileRepository.GetVisibleByIdAsync(
            input.RecipientProfileId, senderProfile != null, cancellationToken);
        if (recipientProfile == null)
        {
            throw new KeyNotFoundException("The recipient could not be found.");
        }

        // KRAV G11 – Business validerar även om tjänsten anropas utanför MVC. Nytt meddelande saknar lästid.
        var message = new Message
        {
            RecipientProfileId = recipientProfile.Id,
            SenderProfileId = senderProfile?.Id,
            SenderName = senderName,
            Content = RequiredText(input.Content, 2000, "Message"),
            SentAtUtc = DateTime.UtcNow
        };

        // TEKNIK Repository och Unit of Work – Add spårar den nya raden och SaveChangesAsync sparar den i databasen.
        _messageRepository.Add(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // KRAV G13 VG3 – inkorgen tillhör den aktiva mottagarprofilen som identifieras via serverns Identity-ID.
    public async Task<IReadOnlyList<MessageDto>> GetInboxAsync(string userId, CancellationToken cancellationToken = default)
    {
        var recipientProfile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (recipientProfile == null)
        {
            throw new KeyNotFoundException("The active recipient profile could not be found.");
        }

        var messages = await _messageRepository.GetReceivedAsync(recipientProfile.Id, cancellationToken);
        return messages.Select(ToMessageDto).ToList();
    }

    // KRAV VG4 VG3 – hämta bara den begärda posten, kontrollera ägarskap och använd samma visningsregel som i inkorgen.
    public async Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedMessageAsync(userId, messageId, cancellationToken);
        if (message == null)
        {
            return null;
        }

        return ToMessageDto(message);
    }

    // KRAV G13 – en läst post behåller sin första lästid. Repositoryt kontrollerar även oläst status i själva SQL-uppdateringen.
    public async Task MarkAsReadAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedMessageAsync(userId, messageId, cancellationToken);
        if (message == null)
        {
            throw new KeyNotFoundException("The message could not be found.");
        }

        if (message.ReadAtUtc == null)
        {
            await _messageRepository.MarkAsReadAsync(message.Id, message.RecipientProfileId, DateTime.UtcNow, cancellationToken);
        }
    }

    // KRAV G14 VG3 – räkna endast aktuell mottagares olästa meddelanden direkt i databasen.
    public async Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var recipientProfile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (recipientProfile == null)
        {
            return 0;
        }

        return await _messageRepository.CountUnreadAsync(recipientProfile.Id, cancellationToken);
    }

    // KRAV VG4 – ägarskapet kontrolleras på nytt vid borttagning, oberoende av den tidigare bekräftelsesidan.
    public async Task DeleteAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedMessageAsync(userId, messageId, cancellationToken);
        if (message == null)
        {
            throw new KeyNotFoundException("The message could not be found.");
        }

        _messageRepository.Remove(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // KRAV G13 VG4 VG3 – en routeparameter är inget behörighetsbevis. Saknade och främmande poster behandlas lika.
    private async Task<Message?> GetOwnedMessageAsync(string userId, int messageId, CancellationToken cancellationToken)
    {
        if (messageId <= 0)
        {
            return null;
        }

        var recipientProfile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (recipientProfile == null)
        {
            return null;
        }

        var message = await _messageRepository.GetByIdAsync(messageId, cancellationToken);
        if (message == null || message.RecipientProfileId != recipientProfile.Id)
        {
            return null;
        }

        return message;
    }

    // KRAV VG3 – behåll tidigare meddelanden men dölj en avaktiverad registrerad avsändares identitet i båda vyerna.
    private static MessageDto ToMessageDto(Message message)
    {
        var senderName = message.SenderName;
        if (message.SenderProfileId != null && message.Sender?.User.IsActive != true)
        {
            senderName = "Deactivated account";
        }

        return new MessageDto
        {
            Id = message.Id,
            SenderName = senderName,
            Content = message.Content,
            SentAtUtc = message.SentAtUtc,
            ReadAtUtc = message.ReadAtUtc
        };
    }

    private static string RequiredText(string? value, int maxLength, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Trim().Length > maxLength)
        {
            throw new ValidationException($"{fieldName} must contain 1 to {maxLength} characters.");
        }

        return value.Trim();
    }
}
