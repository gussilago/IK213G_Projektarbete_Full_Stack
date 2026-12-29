namespace CVSite.Business.DTOs;

// Passes the message and recipient to Business. AnonymousSenderName is only used when signed out.
// The service receives the signed-in sender's Identity ID separately.
// G11: Innehåll och mottagare överförs till Business. AnonymousSenderName används endast utan inloggning. Tjänsten får den autentiserade avsändarens Identity-ID separat.
public class SendMessageDto
{
    public int RecipientProfileId { get; set; }
    public string? AnonymousSenderName { get; set; }
    public string Content { get; set; } = string.Empty;
}
