using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for Education. A profile can have several education entries. Each entry
// needs an owner profile. Cascade deletes the entry if the profile itself is deleted.
// Data: EF Core-konfiguration för Education.
// En profil har flera utbildningar. En utbildning måste ha en ägande profil. Cascade raderar utbildningen om själva profilen tas bort.
public class EducationConfiguration : IEntityTypeConfiguration<Education>
{
    public void Configure(EntityTypeBuilder<Education> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The link is
        // required and one-to-many. When a tracked entry is removed from its owner's list, EF can
        // delete it on SaveChanges.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G4c, G5: Obligatorisk en-till-många-relation. När en spårad utbildning tas bort från den egna samlingen kan EF radera posten vid SaveChanges.
        builder.HasOne(education => education.Profile)
            .WithMany(profile => profile.Education)
            .HasForeignKey(education => education.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
