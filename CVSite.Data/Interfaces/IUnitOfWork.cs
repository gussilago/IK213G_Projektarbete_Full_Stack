using Microsoft.EntityFrameworkCore.Storage;

namespace CVSite.Data.Interfaces;

// Data: samma ApplicationDbContext används av alla repositories och Identity under begäran.
// Business samordnar sparandet genom detta kontrakt så att sammanhörande poster kan ändras tillsammans.
public interface IUnitOfWork
{
    // Sparar alla spårade ändringar i den gemensamma kontexten.
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    // Startar en explicit transaktion om flera sparoperationer måste vara atomära.
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
