using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för Experience.
// En profil kan ha flera erfarenheter. Relationens ProfileId och Cascade ger referensintegritet för erfarenheter som tillhör profilen.
public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV G4c G5 – en profil kan ha flera arbetslivserfarenheter. ProfileId krävs, vilket ger en tydlig ägare för redigering och borttagning.
        builder.HasOne(experience => experience.Profile)
            .WithMany(profile => profile.Experiences)
            .HasForeignKey(experience => experience.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
