using Microsoft.EntityFrameworkCore.Storage;

namespace CVSite.Data.Interfaces;

// Data: The repositories and Identity use the same ApplicationDbContext during the request.
// Business uses this interface to save related changes together.
// Methods/Teknik: Unit of Work collects changes in one DbContext. Business decides when to save.
// CancellationToken is optional and can pass to EF Core. A signal such as RequestAborted can stop
// database work. The default has no signal.
// Data: samma ApplicationDbContext används av alla repositories och Identity under begäran.
// Business samordnar sparandet genom detta kontrakt så att sammanhörande poster kan ändras tillsammans.
// TEKNIK Unit of Work – samma DbContext samlar ändringar från repositories. Business avgör när de ska sparas.
// TEKNIK CancellationToken – ett valfritt avbrottsobjekt kan följa anropet ända till EF Core. Vid en signal, till exempel RequestAborted, kan pågående databas-I/O avbrytas. default innebär ingen sådan signal.
public interface IUnitOfWork
{
    // Saves all tracked changes in the shared context.
    // Sparar alla spårade ändringar i den gemensamma kontexten.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // Starts a transaction when several saves must succeed together.
    // Startar en explicit transaktion om flera sparoperationer måste vara atomära.
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
