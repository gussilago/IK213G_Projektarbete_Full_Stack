using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för ProfileVisit.
// Det sammansatta unika indexet stoppar dubbla besöksnycklar inom en profil. Detta är databasens del av VG1.
public class ProfileVisitConfiguration : IEntityTypeConfiguration<ProfileVisit>
{
    public void Configure(EntityTypeBuilder<ProfileVisit> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV VG1 VG2 – databasindexet garanterar unikhet även om två HTTP-anrop hinner kontrollera samma besök före sparandet.
        builder.HasIndex(visit => new { visit.ProfileId, visit.VisitorKey }).IsUnique();
        builder.HasOne(visit => visit.Profile)
            .WithMany()
            .HasForeignKey(visit => visit.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
