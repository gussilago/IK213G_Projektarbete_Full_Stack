using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// A message always has a recipient. SenderProfileId may be null for anonymous senders. SenderName
// is saved for the inbox. ReadAtUtc is null until the message is read.
// G11, G13, G14, VG4, VG3: Ett meddelande till en profil. Mottagaren finns alltid.
// SenderProfileId kan vara null för anonyma. SenderName sparas för inkorgen och ReadAtUtc är null tills meddelandet lästs.
public class Message
{
    public int Id { get; set; }
    public int RecipientProfileId { get; set; }
    public int? SenderProfileId { get; set; }

    // A registered first and last name can each be 100 characters long, plus a space between them.
    // Registrerat förnamn och efternamn kan vardera ha 100 tecken, plus ett mellanrum.
    [Required, StringLength(201)]
    public string SenderName { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAtUtc { get; set; }

    public virtual Profile Recipient { get; set; } = null!;
    public virtual Profile? Sender { get; set; }
}
