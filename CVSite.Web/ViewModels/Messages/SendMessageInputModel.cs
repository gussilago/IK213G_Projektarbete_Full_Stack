using System.ComponentModel.DataAnnotations;

namespace CVSite.Web.ViewModels.Messages;

// Web: formulärets mottagar-ID, anonymt namn och meddelandetext (G11). Inloggad avsändares identitet hämtas från servern; det anonyma namnet krävs villkorligt i controllern.
public class SendMessageInputModel
{
    [Range(1, int.MaxValue)]
    public int RecipientProfileId { get; set; }

    [StringLength(100)]
    public string? AnonymousSenderName { get; set; }

    [Required, StringLength(2000)]
    public string Content { get; set; } = string.Empty;
}
