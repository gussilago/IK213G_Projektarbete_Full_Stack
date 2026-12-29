using CVSite.Data.Configurations;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CVSite.Data;

// Data: Connects the app to SQL Server and sets the tables and links EF Core uses.
// Methods/Teknik: EF Core, Identity and Unit of Work. One DbContext is shared during a request so
// changes can be saved together. We use async/await for database calls and run them in order on
// the same context.
// Data: Kopplar appen till SQL Server och anger vilka tabeller och relationer EF Core använder.
// Teknik: EF Core, Identity och Unit of Work. Samma DbContext delas under en begäran så att ändringarna kan sparas tillsammans.
// Databasanrop kan inväntas med async/await. Vi kör dem i ordning när de använder samma kontext.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Education> Education => Set<Education>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<ProfileImage> ProfileImages => Set<ProfileImage>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectMembership> ProjectMemberships => Set<ProjectMembership>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<ProfileVisit> ProfileVisits => Set<ProfileVisit>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // The base method sets up the standard Identity tables. Our own settings then add the CV
        // links and indexes.
        // Base-metoden konfigurerar Identitys standardtabeller. De egna konfigurationerna anger sedan CV-relationer och index.
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new ProfileConfiguration());
        builder.ApplyConfiguration(new SkillConfiguration());
        builder.ApplyConfiguration(new EducationConfiguration());
        builder.ApplyConfiguration(new ExperienceConfiguration());
        builder.ApplyConfiguration(new ProfileImageConfiguration());
        builder.ApplyConfiguration(new ProjectConfiguration());
        builder.ApplyConfiguration(new ProjectMembershipConfiguration());
        builder.ApplyConfiguration(new MessageConfiguration());
        builder.ApplyConfiguration(new ProfileVisitConfiguration());
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        // Business uses a transaction when several SaveChanges calls must succeed together, such
        // as saving an account and profile.
        // Business använder transaktionen när flera SaveChanges måste lyckas tillsammans, t.ex. konto och profil.
        return Database.BeginTransactionAsync(cancellationToken);
    }
}
