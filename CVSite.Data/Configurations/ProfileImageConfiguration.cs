using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för ProfileImage.
// Lagrar bildens bytes som varbinary(max). En bild hör till exakt en profil och dess nyckel är också ProfileId.
public class ProfileImageConfiguration : IEntityTypeConfiguration<ProfileImage>
{
    public void Configure(EntityTypeBuilder<ProfileImage> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV G4d – varbinary(max) lagrar filens bytes i SQL Server. En-till-en-relationen med ProfileId begränsar varje profil till en bild.
        builder.Property(image => image.ImageData).HasColumnType("varbinary(max)");
        builder.HasOne(image => image.Profile)
            .WithOne(profile => profile.ProfileImage)
            .HasForeignKey<ProfileImage>(image => image.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
