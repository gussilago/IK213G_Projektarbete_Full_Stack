using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for Experience. A profile can have several work experience entries.
// ProfileId and Cascade keep those entries linked to their owner.
// Data: EF Core-konfiguration för Experience.
// En profil kan ha flera erfarenheter. Relationens ProfileId och Cascade ger referensintegritet för erfarenheter som tillhör profilen.
public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. A profile can
        // have several work experience entries. Required ProfileId makes the owner clear when
        // editing or deleting.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G4c, G5: En profil kan ha flera arbetslivserfarenheter. ProfileId krävs, vilket ger en tydlig ägare för redigering och borttagning.
        builder.HasOne(experience => experience.Profile)
            .WithMany(profile => profile.Experiences)
            .HasForeignKey(experience => experience.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
