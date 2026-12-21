using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för Education.
// En profil har flera utbildningar. En utbildning måste ha en ägande profil. Cascade raderar utbildningen om själva profilen tas bort.
public class EducationConfiguration : IEntityTypeConfiguration<Education>
{
    public void Configure(EntityTypeBuilder<Education> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV G4c G5 – obligatorisk en-till-många-relation. När en spårad utbildning tas bort från den egna samlingen kan EF radera posten vid SaveChanges.
        builder.HasOne(education => education.Profile)
            .WithMany(profile => profile.Education)
            .HasForeignKey(education => education.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
