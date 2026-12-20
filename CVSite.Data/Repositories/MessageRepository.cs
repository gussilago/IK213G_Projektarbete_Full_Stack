using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CVSite.Data.Repositories;

// Data: använder EF för meddelanden. Metoderna tar profil-ID i stället för Identity-ID eftersom relationerna i meddelandetabellen går till Profile.
public class MessageRepository : RepositoryBase<Message>, IMessageRepository
{
    public MessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Message?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Grunduppslag på primärnyckeln. Business måste sedan kontrollera RecipientProfileId.
        // FindAsync garanterar inte att avsändarens Profile eller User laddas.
        return await Context.Messages.FindAsync(new object[] { id }, cancellationToken);
    }

    public Task<IReadOnlyList<Message>> GetReceivedAsync(int recipientProfileId, CancellationToken cancellationToken = default)
    {
        // TODO G13: Filtrera Messages med RecipientProfileId == recipientProfileId, sortera efter SentAtUtc fallande och returnera ToListAsync.
        // VG3: Avsändarens aktiva status ska kontrolleras med en uttrycklig fråga innan Business mappar SenderName till visning.
        throw new NotImplementedException();
    }

    public Task<int> CountUnreadAsync(int recipientProfileId, CancellationToken cancellationToken = default)
    {
        // TODO G14: Använd CountAsync med mottagarens profil-ID och ReadAtUtc == null. Räkna i SQL så att inkorgens innehåll inte behöver hämtas.
        throw new NotImplementedException();
    }
}
