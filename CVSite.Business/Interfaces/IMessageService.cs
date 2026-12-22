using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: meddelanden och mottagarens rättigheter. Web lämnar autentiserat användar-ID separat från formulärets DTO.
public interface IMessageService
{
    // KRAV G11 G6 G7 VG3 – skickar till en synlig aktiv profil från autentiserad eller anonym avsändare.
    Task SendAsync(SendMessageDto input, string? senderUserId, CancellationToken cancellationToken = default);

    // KRAV G13 VG3 – returnerar endast den aktiva, inloggade mottagarens meddelanden.
    Task<IReadOnlyList<MessageDto>> GetInboxAsync(string userId, CancellationToken cancellationToken = default);

    // KRAV VG4 VG3 – hämtar ett enskilt mottaget meddelande för bekräftelsevyn.
    // Returnerar null om posten saknas eller inte tillhör den aktiva, autentiserade mottagaren.
    Task<MessageDto?> GetReceivedMessageAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // KRAV G13 – markerar ett meddelande efter mottagarkontroll och bevarar den första lästiden.
    Task MarkAsReadAsync(string userId, int messageId, CancellationToken cancellationToken = default);

    // KRAV G14 – returnerar antalet olästa i den egna inkorgen.
    Task<int> CountUnreadAsync(string userId, CancellationToken cancellationToken = default);

    // KRAV VG4 – raderar ett mottaget meddelande efter en ny ägarkontroll vid POST.
    Task DeleteAsync(string userId, int messageId, CancellationToken cancellationToken = default);
}
