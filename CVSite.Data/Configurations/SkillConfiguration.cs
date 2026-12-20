using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för Skill.
// Det sammansatta unika indexet för ProfileId och NormalizedName stoppar upprepade kompetenser. Sökindexet stöder VG5 och VG6.
public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        builder.HasIndex(skill => new { skill.ProfileId, skill.NormalizedName }).IsUnique();
        builder.HasIndex(skill => skill.NormalizedName);
        builder.HasOne(skill => skill.Profile)
            .WithMany(profile => profile.Skills)
            .HasForeignKey(skill => skill.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
