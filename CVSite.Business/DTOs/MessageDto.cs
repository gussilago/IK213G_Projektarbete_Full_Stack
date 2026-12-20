namespace CVSite.Business.DTOs;

// Business: meddelandedata för mottagarens inkorg och bekräftelsevy. Null i ReadAtUtc betyder oläst. Business kontrollerar mottagaren före mappning.
public class MessageDto
{
    public int Id { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
