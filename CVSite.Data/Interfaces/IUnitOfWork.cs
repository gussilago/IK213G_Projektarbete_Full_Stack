using Microsoft.EntityFrameworkCore.Storage;

namespace CVSite.Data.Interfaces;

// Data: samma ApplicationDbContext används av alla repositories och Identity under begäran.
// Business samordnar sparandet genom detta kontrakt så att sammanhörande poster kan ändras tillsammans.
// TEKNIK Unit of Work – samma DbContext samlar ändringar från repositories. Business avgör när de ska sparas.
// TEKNIK CancellationToken – ett valfritt avbrottsobjekt kan följa anropet ända till EF Core. Vid en signal, till exempel RequestAborted, kan pågående databas-I/O avbrytas. default innebär ingen sådan signal.
public interface IUnitOfWork
{
    // Sparar alla spårade ändringar i den gemensamma kontexten.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // Startar en explicit transaktion om flera sparoperationer måste vara atomära.
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
