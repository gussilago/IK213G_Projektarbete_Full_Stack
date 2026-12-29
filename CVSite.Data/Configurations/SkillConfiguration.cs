using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for Skill. The unique index on ProfileId and NormalizedName prevents
// duplicate skills. The search index helps with skill search and similar profiles.
// Data: EF Core-konfiguration för Skill.
// Det sammansatta unika indexet för ProfileId och NormalizedName stoppar upprepade kompetenser. Sökindexet stöder VG5 och VG6.
public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The business
        // rule and unique index prevent duplicates in a profile and help with skill search.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G4c, VG6: Affärsregel och unikt index samverkar för att förhindra dubbletter inom en profil och förenkla kompetenssökning.
        builder.HasIndex(skill => new { skill.ProfileId, skill.NormalizedName }).IsUnique();
        builder.HasIndex(skill => skill.NormalizedName);
        builder.HasOne(skill => skill.Profile)
            .WithMany(profile => profile.Skills)
            .HasForeignKey(skill => skill.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
