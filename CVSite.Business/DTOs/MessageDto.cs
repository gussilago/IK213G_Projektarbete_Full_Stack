namespace CVSite.Business.DTOs;

// Holds message data for the recipient's inbox and confirmation page. A null ReadAtUtc means
// unread. Business checks the recipient and whether the sender is active before mapping the data.
// G13, G14, VG4, VG3: Meddelandedata för mottagarens inkorg och bekräftelsevy. Null i ReadAtUtc betyder oläst. Business kontrollerar mottagaren och avsändarens aktivitetsstatus före mappning.
public class MessageDto
{
    public int Id { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
