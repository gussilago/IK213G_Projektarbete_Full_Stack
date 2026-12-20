using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: meddelanden och mottagarens rättigheter. Web lämnar autentiserat användar-ID separat från formulärets DTO.
public interface IMessageService
{
    // G11: skickar till en synlig aktiv profil från autentiserad eller anonym avsändare.
    Task SendAsync(SendMessageDto input, string? senderUserId, CancellationToken cancellationToken = default);

    // G13: returnerar endast den inloggade mottagarens meddelanden.
    Task<IReadOnlyList<MessageDto>> GetInboxAsync(string userId, CancellationToken cancellationToken = default);

    // VG4: hämtar ett enskilt mottaget meddelande för bekräftelsevyn.
    // Returnerar null om posten saknas eller inte tillhör den aktiva, autentiserade mottagaren.
    Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // G13: markerar ett meddelande efter mottagarkontroll.
    Task MarkAsReadAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // G14: returnerar antalet olästa i den egna inkorgen.
    Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default);

    // VG4: raderar ett mottaget meddelande efter ägar- och bekräftelsekontroll.
    Task DeleteAsync(string userId, int messageId, CancellationToken cancellationToken = default);
}
