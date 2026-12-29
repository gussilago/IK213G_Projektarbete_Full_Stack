using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: Gets a recipient's messages and counts unread messages in the database.
// Methods/Teknik: EF Core and LINQ. The inbox loads the senders together when several messages
// need them.
// Data: Hämtar meddelanden för en mottagare och räknar olästa meddelanden i databasen.
// Teknik: EF Core och LINQ. Inkorgen laddar avsändarna tillsammans när uppgifterna behövs för flera meddelanden.
// G11, G13, G14, VG4: Meddelanden och lässtatus.
public class MessageRepository : RepositoryBase<Message>, IMessageRepository
{
    public MessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    // FindAsync gets one message by its primary key. Business checks that it belongs to the
    // recipient.
    // Methods/Teknik: Lazy Loading gets the sender's profile and account when Business needs the
    // account status.
    // G13, VG4, VG3: FindAsync hämtar en post via primärnyckeln, och Business kontrollerar mottagarens ägarskap.
    // TEKNIK lazy loading – avsändarens profil och konto hämtas först när Business behöver aktivitetsstatus för visningen.
    public async Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await Context.Messages.FindAsync(new object[] { id }, cancellationToken);
    }

    // Filter and sort in SQL. Include avoids a separate Lazy Loading query for each sender.
    // G13, VG3: Filtrera och sortera i SQL. Include används här för att undvika separata lazy loading-frågor för varje avsändare.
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

    // SQL sets the read time only if the message is still unread.
    // Methods/Teknik: ExecuteUpdateAsync keeps the first read time even if two tabs mark the
    // message at once.
    // G13: Vi uppdaterar lästiden direkt i SQL, bara om meddelandet fortfarande är oläst.
    // Teknik: ExecuteUpdateAsync gör att den första lästiden ligger kvar även om två flikar markerar samtidigt.
    public async Task MarkAsReadAsync(int id, int recipientProfileId, DateTime readAtUtc, CancellationToken cancellationToken = default)
    {
        await Context.Messages
            .Where(message => message.Id == id && message.RecipientProfileId == recipientProfileId && message.ReadAtUtc == null)
            .ExecuteUpdateAsync(setters => setters.SetProperty(message => message.ReadAtUtc, readAtUtc), cancellationToken);
    }

    // CountAsync counts rows in SQL without loading the inbox into memory first.
    // G14: CountAsync räknar rader i SQL utan att inkorgen först laddas i minnet.
    public Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default)
    {
        return Context.Messages.CountAsync(
            message => message.RecipientProfileId == recipientProfileId && message.ReadAtUtc == null, cancellationToken);
    }
}
