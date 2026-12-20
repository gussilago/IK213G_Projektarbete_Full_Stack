namespace CVSite.Business.DTOs;

// Business: innehåll och mottagare för G11. AnonymousSenderName används endast utan inloggning. Tjänsten får den autentiserade avsändarens ID separat.
public class SendMessageDto
{
    public int RecipientProfileId { get; set; }
    public string? AnonymousSenderName { get; set; }
    public string Content { get; set; } = string.Empty;
}
