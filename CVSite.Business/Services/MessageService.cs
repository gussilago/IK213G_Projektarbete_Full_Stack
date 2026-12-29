using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using CVSite.Business.Interfaces;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;

namespace CVSite.Business.Services;

// Business: Decides who can send, read and delete messages. It also handles the unread count and
// checks active accounts.
// Methods/Teknik: Repository and Unit of Work. We wait for SQL with async and pass on the
// cancellation signal if the visitor leaves.
// Business: Bestämmer vem som får skicka, läsa och ta bort meddelanden.
// Teknik: Repository och Unit of Work. Vi väntar asynkront på SQL och skickar vidare avbrottssignalen om besökaren lämnar sidan.
// G11, G13, G14, VG4, VG3: Meddelanden, oläst räknare, borttagning och aktiva konton.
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

    // Looks up the sender by Identity ID. The same visibility rule as the CV applies to the
    // recipient.
    // G11, G6, G7, VG3: Avsändaren hämtas från Identity-ID. Samma synlighetsregel som för CV används för mottagaren.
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

            // The signed-in sender's name and ID come from their profile on the server. The form
            // does not set them.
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

        // Business checks the message even if the service is called outside MVC. A new message has
        // no read time.
        // G11: Business validerar även om tjänsten anropas utanför MVC. Nytt meddelande saknar lästid.
        var message = new Message
        {
            RecipientProfileId = recipientProfile.Id,
            SenderProfileId = senderProfile?.Id,
            SenderName = senderName,
            Content = RequiredText(input.Content, 2000, "Message"),
            SentAtUtc = DateTime.UtcNow
        };

        // Methods/Teknik: Repository and Unit of Work. Add tracks the new row. SaveChangesAsync
        // writes it to the database.
        // TEKNIK Repository och Unit of Work – Add spårar den nya raden och SaveChangesAsync sparar den i databasen.
        _messageRepository.Add(message);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    // The inbox belongs to the active recipient found using the server's Identity ID.
    // G13, VG3: Inkorgen tillhör den aktiva mottagarprofilen som identifieras via serverns Identity-ID.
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

    // Gets only the requested message, checks ownership and uses the same display rule as the
    // inbox.
    // VG4, VG3: Hämta bara den begärda posten, kontrollera ägarskap och använd samma visningsregel som i inkorgen.
    public async Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default)
    {
        var message = await GetOwnedMessageAsync(userId, messageId, cancellationToken);
        if (message == null)
        {
            return null;
        }

        return ToMessageDto(message);
    }

    // A read message keeps its first read time. The repository checks that it is still unread in
    // the SQL update.
    // G13: En läst post behåller sin första lästid. Repositoryt kontrollerar även oläst status i själva SQL-uppdateringen.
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

    // Counts unread messages for the current recipient in the database.
    // G14, VG3: Räkna endast aktuell mottagares olästa meddelanden direkt i databasen.
    public async Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default)
    {
        var recipientProfile = await _profileRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (recipientProfile == null)
        {
            return 0;
        }

        return await _messageRepository.CountUnreadAsync(recipientProfile.Id, cancellationToken);
    }

    // Checks the owner again when deleting, even after the confirmation page.
    // VG4: Ägarskapet kontrolleras på nytt vid borttagning, oberoende av den tidigare bekräftelsesidan.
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

    // An ID in the URL does not give access. Missing messages and messages owned by someone else
    // are handled the same way.
    // G13, VG4, VG3: En routeparameter är inget behörighetsbevis. Saknade och främmande poster behandlas lika.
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

    // Keeps old messages but hides a deactivated registered sender's identity in both views.
    // VG3: Behåll tidigare meddelanden men dölj en avaktiverad registrerad avsändares identitet i båda vyerna.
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
