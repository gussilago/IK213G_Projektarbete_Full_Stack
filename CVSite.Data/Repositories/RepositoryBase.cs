namespace CVSite.Data.Repositories;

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
        // EF börjar spåra entiteten som ny. IUnitOfWork.SaveChangesAsync gör sedan ändringen beständig.
        Context.Set<TEntity>().Add(entity);
    }

    public void Remove(TEntity entity)
    {
        // EF markerar entiteten för fysisk borttagning. Business ansvarar för att den är tillåten och sedan sparas.
        Context.Set<TEntity>().Remove(entity);
    }
}
