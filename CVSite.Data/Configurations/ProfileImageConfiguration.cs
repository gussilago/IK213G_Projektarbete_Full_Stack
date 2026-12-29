using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for ProfileImage. Stores picture bytes as varbinary(max). Each picture
// belongs to one profile and uses ProfileId as its key.
// Data: EF Core-konfiguration för ProfileImage.
// Lagrar bildens bytes som varbinary(max). En bild hör till exakt en profil och dess nyckel är också ProfileId.
public class ProfileImageConfiguration : IEntityTypeConfiguration<ProfileImage>
{
    public void Configure(EntityTypeBuilder<ProfileImage> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. SQL Server
        // stores the file bytes in varbinary(max). The one-to-one link with ProfileId allows one
        // picture per profile.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G4d: Varbinary(max) lagrar filens bytes i SQL Server. En-till-en-relationen med ProfileId begränsar varje profil till en bild.
        builder.Property(image => image.ImageData).HasColumnType("varbinary(max)");
        builder.HasOne(image => image.Profile)
            .WithOne(profile => profile.ProfileImage)
            .HasForeignKey<ProfileImage>(image => image.ProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
