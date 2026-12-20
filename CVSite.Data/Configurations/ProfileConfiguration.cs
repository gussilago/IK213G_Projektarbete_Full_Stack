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
        builder.HasIndex(profile => profile.UserId).IsUnique();
        builder.HasOne(profile => profile.User)
            .WithOne(user => user.Profile)
            .HasForeignKey<Profile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
