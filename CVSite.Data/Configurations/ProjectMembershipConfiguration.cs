using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for ProjectMembership. Sets the two-field key for the many-to-many link
// table. Restrict means the membership must be handled before a row can be deleted.
// Data: EF Core-konfiguration för ProjectMembership.
// Konfigurerar kopplingstabellens sammansatta nyckel för många-till-många. Restrict kräver att medlemskapet hanteras medvetet vid fysisk radering.
public class ProjectMembershipConfiguration : IEntityTypeConfiguration<ProjectMembership>
{
    public void Configure(EntityTypeBuilder<ProjectMembership> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The link table
        // connects profiles and projects. Lazy Loading follows these links when building the CV.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G5, G7: Kopplingstabellen binder samman profiler och projekt. Lazy loading följer dessa relationer när CV:t byggs.
        builder.HasKey(membership => new { membership.ProjectId, membership.ProfileId });
        builder.HasOne(membership => membership.Project)
            .WithMany(project => project.Members)
            .HasForeignKey(membership => membership.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(membership => membership.Profile)
            .WithMany(profile => profile.ProjectMemberships)
            .HasForeignKey(membership => membership.ProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
