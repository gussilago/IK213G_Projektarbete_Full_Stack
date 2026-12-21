using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// KRAV G11 G13 G14 VG4 – meddelandefrågor använder profil-ID eftersom relationerna går till Profile.
public class MessageRepository : RepositoryBase<Message>, IMessageRepository
{
    public MessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    // KRAV G13 VG4 VG3 – FindAsync hämtar en post via primärnyckeln, och Business kontrollerar mottagarens ägarskap.
    // TEKNIK lazy loading – avsändarens profil och konto hämtas först när Business behöver aktivitetsstatus för visningen.
    public async Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Messages.FindAsync(new object[] { id }, cancellationToken);
    }

    // KRAV G13 VG3 – filtrera och sortera i SQL. Include används här för att undvika separata lazy loading-frågor för varje avsändare.
    public async Task<IReadOnlyList<Message>> GetReceivedAsync(int recipientProfileId, CancellationToken cancellationToken = default)
    {
        return await Context.Messages
            .AsNoTracking()
            .Where(message => message.RecipientProfileId == recipientProfileId)
            .Include(message => message.Sender)
            .ThenInclude(sender => sender!.User)
            .OrderByDescending(message => message.SentAtUtc)
            .ThenByDescending(message => message.Id)
            .ToListAsync(cancellationToken);
    }

    // KRAV G13 – Where begränsar uppdateringen till mottagarens olästa meddelande. SetProperty sätter lästiden.
    // TEKNIK EF Core – ExecuteUpdateAsync skickar ändringen direkt till SQL utan SaveChangesAsync. Villkoret bevarar första lästiden även vid samtidiga anrop.
    public async Task MarkAsReadAsync(int id, int recipientProfileId, DateTime readAtUtc, CancellationToken cancellationToken = default)
    {
        await Context.Messages
            .Where(message => message.Id == id && message.RecipientProfileId == recipientProfileId && message.ReadAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(message => message.ReadAtUtc, readAtUtc), cancellationToken);
    }

    // KRAV G14 – CountAsync räknar rader i SQL utan att inkorgen först laddas i minnet.
    public Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default)
    {
        return Context.Messages.CountAsync(
            message => message.RecipientProfileId == recipientProfileId && message.ReadAtUtc == null, cancellationToken);
    }
}
