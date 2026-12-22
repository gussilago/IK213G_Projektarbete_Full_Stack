namespace CVSite.Business.DTOs;

// KRAV G13 G14 VG4 VG3 – meddelandedata för mottagarens inkorg och bekräftelsevy. Null i ReadAtUtc betyder oläst. Business kontrollerar mottagaren och avsändarens aktivitetsstatus före mappning.
public class MessageDto
{
    public int Id { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime SentAtUtc { get; set; }
    public DateTime? ReadAtUtc { get; set; }
}
