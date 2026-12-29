namespace CVSite.Data.Repositories;

// Data: Shared base class for Add and Remove. TEntity is the entity a subclass uses, such as
// Message. Subclasses use the protected Context for queries.
// Methods/Teknik: Inheritance and generics let us share Add and Remove. The base class uses the
// existing context and leaves saving to the caller.
// Data: en abstrakt basklass för gemensamma Add/Remove-operationer. TEntity är den entitetstyp som
// underklassen arbetar med, exempelvis Message. Protected Context används i konkreta frågor.
// Basklassen skapar ingen egen kontext och beslutar aldrig när data sparas.
// TEKNIK arv och generics – TEntity anger vilken entitet underklassen använder. Gemensamma Add/Remove-metoder återanvänds utan att skapa en ny kontext eller spara själva.
public abstract class RepositoryBase<TEntity> where TEntity : class
{
    protected ApplicationDbContext Context { get; }

    protected RepositoryBase(ApplicationDbContext context)
    {
        Context = context;
    }

    public void Add(TEntity entity)
    {
        // EF starts tracking the entity as new. IUnitOfWork.SaveChangesAsync writes it to the
        // database.
        // EF börjar spåra entiteten som ny. IUnitOfWork.SaveChangesAsync gör sedan ändringen beständig.
        Context.Set<TEntity>().Add(entity);
    }

    public void Remove(TEntity entity)
    {
        // EF marks the entity for deletion. Business checks that this is allowed and saves the
        // change.
        // EF markerar entiteten för fysisk borttagning. Business ansvarar för att den är tillåten och sedan sparas.
        Context.Set<TEntity>().Remove(entity);
    }
}
