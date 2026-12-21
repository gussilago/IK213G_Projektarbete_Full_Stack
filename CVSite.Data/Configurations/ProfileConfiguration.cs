using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för Profile.
// Gör UserId unik och konfigurerar en-till-en mellan Profile och ApplicationUser. Restrict skyddar CV-data om ett konto skulle raderas.
public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // KRAV G3 G4b VG3 – den unika främmande nyckeln ger en profil per Identity-konto. Restrict vid fysisk radering skyddar profildata.
        builder.HasIndex(profile => profile.UserId).IsUnique();
        builder.HasOne(profile => profile.User)
            .WithOne(user => user.Profile)
            .HasForeignKey<Profile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
