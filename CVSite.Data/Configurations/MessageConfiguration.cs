using CVSite.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CVSite.Data.Configurations;

// Data: EF Core-konfiguration för Message.
// Meddelanden har en obligatorisk mottagare och en valfri avsändare. Indexet stöder inkorg och oläst räknare.
// Restrict på båda relationerna förhindrar oavsiktlig radering och dubbla kaskadvägar i SQL Server.
public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        // EF anropar metoden när ApplicationDbContext bygger databasmodellen.
        // Hela det registrerade namnet ska kunna sparas; anonymt namn valideras separat i Web och Business.
        builder.Property(message => message.SenderName).HasMaxLength(201);
        builder.HasIndex(message => new { message.RecipientProfileId, message.ReadAtUtc });
        // Båda kontakterna bevaras och skapar inga dubbla kaskadvägar.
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
