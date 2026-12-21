using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för ProjectMembership.
// Konfigurerar kopplingstabellens sammansatta nyckel för många-till-många. Restrict kräver att medlemskapet hanteras medvetet vid fysisk radering.
public class ProjectMembershipConfiguration : IEntityTypeConfiguration<ProjectMembership>
{
    public void Configure(EntityTypeBuilder<ProjectMembership> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV G5 G7 – kopplingstabellen binder samman profiler och projekt. Lazy loading följer dessa relationer när CV:t byggs.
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
