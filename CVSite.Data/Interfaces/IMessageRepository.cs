using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: meddelandefrågor och ändringar. Business använder kontraktet för att kontrollera mottagarens behörighet och spara tillåtna ändringar.
public interface IMessageRepository
{
    // KRAV G13 VG4 – hämtar en post för mottagarkontroll i Business.
    Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // KRAV G13 VG3 – hämtar den angivna profilens inkorg.
    Task<IReadOnlyList<Message>> GetReceivedAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // KRAV G13 – sparar lästiden direkt i SQL endast om posten fortfarande är oläst.
    Task MarkAsReadAsync(int id, int recipientProfileId, DateTime readAtUtc, CancellationToken cancellationToken = default);

    // KRAV G14 – räknar olästa meddelanden direkt i SQL.
    Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // KRAV G11 – markerar ett meddelande för infogning.
    void Add(Message message);

    // KRAV VG4 – markerar ett meddelande för borttagning efter Business kontroll.
    void Remove(Message message);
}
