using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core setup for messages. A message needs a recipient but the sender is optional. The
// index helps the inbox and unread count. Restrict on both links prevents accidental deletion and
// two cascade paths in SQL Server.
// G11, G13, G14, VG4, VG3: EF Core-konfiguration för meddelanden.
// Meddelanden har en obligatorisk mottagare och en valfri avsändare. Indexet stöder inkorg och oläst räknare.
// Restrict på båda relationerna förhindrar oavsiktlig radering och dubbla kaskadvägar i SQL Server.
public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        // EF calls this method when ApplicationDbContext builds the database model. The full
        // registered name needs to fit. Web and Business check anonymous names separately.
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // Hela det registrerade namnet ska kunna sparas; anonymt namn valideras separat i Web och Business.
        builder.Property(message => message.SenderName).HasMaxLength(201);
        builder.HasIndex(message => new { message.RecipientProfileId, message.ReadAtUtc });
        // Restrict prevents a profile deletion from accidentally removing related messages.
        // VG3: Restrict förhindrar att en profil raderas samtidigt som relaterade meddelanden av misstag försvinner.
        builder.HasOne(message => message.Recipient)
            .WithMany()
            .HasForeignKey(message => message.RecipientProfileId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(message => message.Sender)
            .WithMany()
            .HasForeignKey(message => message.SenderProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
