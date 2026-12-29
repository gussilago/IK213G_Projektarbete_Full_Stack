using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Handles messages and what recipients can do. Web passes the signed-in user ID
// separately from the form DTO.
// Business: meddelanden och mottagarens rättigheter. Web lämnar autentiserat användar-ID separat från formulärets DTO.
public interface IMessageService
{
    // Sends to a visible, active profile from a signed-in or anonymous sender.
    // G11, G6, G7, VG3: Skickar till en synlig aktiv profil från autentiserad eller anonym avsändare.
    Task SendAsync(SendMessageDto input, string? senderUserId, CancellationToken cancellationToken = default);

    // Returns messages for the active, signed-in recipient only.
    // G13, VG3: Returnerar endast den aktiva, inloggade mottagarens meddelanden.
    Task<IReadOnlyList<MessageDto>> GetInboxAsync(string userId, CancellationToken cancellationToken = default);

    // Gets one received message for the confirmation page. Returns null if the message is missing
    // or belongs to someone else.
    // VG4, VG3: Hämtar ett enskilt mottaget meddelande för bekräftelsevyn.
    // Returnerar null om posten saknas eller inte tillhör den aktiva, autentiserade mottagaren.
    Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // Checks the recipient, then marks the message as read and keeps its first read time.
    // G13: Markerar ett meddelande efter mottagarkontroll och bevarar den första lästiden.
    Task MarkAsReadAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // Returns the unread count for the user's own inbox.
    // G14: Returnerar antalet olästa i den egna inkorgen.
    Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default);

    // Checks ownership again on POST before deleting a received message.
    // VG4: Raderar ett mottaget meddelande efter en ny ägarkontroll vid POST.
    Task DeleteAsync(string userId, int messageId, CancellationToken cancellationToken = default);
}
