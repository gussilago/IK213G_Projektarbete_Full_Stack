using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: meddelandefrågor och spårade ändringar. Business använder kontraktet för mottagarbehörighet och när en operation ska sparas.
public interface IMessageRepository
{
    // Hämtar en post för senare mottagarkontroll i Business.
    Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Läser den angivna profilens inkorg.
    Task<IReadOnlyList<Message>> GetReceivedAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // Räknar olästa meddelanden direkt i SQL.
    Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default);

    // Markerar ett meddelande för infogning.
    void Add(Message message);

    // Markerar ett meddelande för borttagning efter Business kontroll.
    void Remove(Message message);
}
