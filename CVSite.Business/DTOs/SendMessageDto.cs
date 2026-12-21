namespace CVSite.Business.DTOs;

// KRAV G11 – innehåll och mottagare överförs till Business. AnonymousSenderName används endast utan inloggning. Tjänsten får den autentiserade avsändarens Identity-ID separat.
public class SendMessageDto
{
    public int RecipientProfileId { get; set; }
    public string? AnonymousSenderName { get; set; }
    public string Content { get; set; } = string.Empty;
}
