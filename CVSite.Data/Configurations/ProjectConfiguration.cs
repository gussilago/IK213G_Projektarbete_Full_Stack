using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for Project. An index on the creation time helps find the latest project.
// The Creator link uses Restrict. The project and its members stay when an account is deactivated.
// Data: EF Core-konfiguration för Project.
// Indexet på skapandetid underlättar G1. Projektets Creator-relation använder Restrict så projekt och deltagare bevaras vid kontoavaktivering.
public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        builder.HasIndex(project => project.CreatedAtUtc);
        builder.HasOne(project => project.CreatedByProfile)
            .WithMany()
            .HasForeignKey(project => project.CreatedByProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
