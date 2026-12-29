using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: Defines message queries and updates. Business uses the interface to check recipient access
// and save allowed changes.
// Data: meddelandefrågor och ändringar. Business använder kontraktet för att kontrollera mottagarens behörighet och spara tillåtna ändringar.
public interface IMessageRepository
{
    // Gets one message for Business to check the recipient.
    // G13, VG4: Hämtar en post för mottagarkontroll i Business.
    Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Gets the inbox for the given profile.
    // G13, VG3: Hämtar den angivna profilens inkorg.
    Task<IReadOnlyList<Message>> GetReceivedAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // Writes the read time in SQL only if the message is still unread.
    // G13: Sparar lästiden direkt i SQL endast om posten fortfarande är oläst.
    Task MarkAsReadAsync(int id, int recipientProfileId, DateTime readAtUtc, CancellationToken cancellationToken = default);

    // Counts unread messages in SQL.
    // G14: Räknar olästa meddelanden direkt i SQL.
    Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // Marks a message to be added.
    // G11: Markerar ett meddelande för infogning.
    void Add(Message message);

    // Marks a message to be deleted after Business checks access.
    // VG4: Markerar ett meddelande för borttagning efter Business kontroll.
    void Remove(Message message);
}
