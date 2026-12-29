using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for ProfileVisit. The unique index on both fields prevents duplicate visitor
// keys for the same profile.
// Data: EF Core-konfiguration för ProfileVisit.
// Det sammansatta unika indexet stoppar dubbla besöksnycklar inom en profil. Detta är databasens del av VG1.
public class ProfileVisitConfiguration : IEntityTypeConfiguration<ProfileVisit>
{
    public void Configure(EntityTypeBuilder<ProfileVisit> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The database
        // index keeps visits unique even when two HTTP requests check for the same visit before
        // saving.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // VG1, VG2: Databasindexet garanterar unikhet även om två HTTP-anrop hinner kontrollera samma besök före sparandet.
        builder.HasIndex(visit => new { visit.ProfileId, visit.VisitorKey }).IsUnique();
        builder.HasOne(visit => visit.Profile)
            .WithMany()
            .HasForeignKey(visit => visit.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
