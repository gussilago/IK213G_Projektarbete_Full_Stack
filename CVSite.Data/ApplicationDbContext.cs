using CVSite.Data.Configurations;
using CVSite.Data.Entities;
using CVSite.Data.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace CVSite.Data;

// Data: länken till SQL Server. IdentityDbContext ärver DbContext och lägger till Identitys tabeller.
// Varje DbSet används för LINQ-frågor och ändringar av en entitetstyp. En scoped kontext delas av
// Identity, repositories och IUnitOfWork under samma begäran; kontexten spårar ändringar åt EF.
// TEKNIK DbContext – EF håller reda på nya, ändrade och borttagna entiteter till SaveChangesAsync. Scoped livstid ger en gemensam kontext per HTTP-begäran.
// TEKNIK async/await – kontexten används sekventiellt inom begäran. Väntan på SQL kan ske asynkront, men parallella frågor i samma DbContext ska undvikas.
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
        // Business använder transaktionen när flera SaveChanges måste lyckas tillsammans, t.ex. konto och profil.
        return Database.BeginTransactionAsync(cancellationToken);
    }
}
