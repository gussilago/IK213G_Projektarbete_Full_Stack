using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for Profile. Unique UserId links one profile to one ApplicationUser.
// Restrict protects CV data if an account is deleted.
// Data: EF Core-konfiguration för Profile.
// Gör UserId unik och konfigurerar en-till-en mellan Profile och ApplicationUser. Restrict skyddar CV-data om ett konto skulle raderas.
public class ProfileConfiguration : IEntityTypeConfiguration<Profile>
{
    public void Configure(EntityTypeBuilder<Profile> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The unique
        // foreign key gives one profile per Identity account. Restrict protects profile data if
        // the account is deleted.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // G3, G4b, VG3: Den unika främmande nyckeln ger en profil per Identity-konto. Restrict vid fysisk radering skyddar profildata.
        builder.HasIndex(profile => profile.UserId).IsUnique();
        builder.HasOne(profile => profile.User)
            .WithOne(user => user.Profile)
            .HasForeignKey<Profile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
