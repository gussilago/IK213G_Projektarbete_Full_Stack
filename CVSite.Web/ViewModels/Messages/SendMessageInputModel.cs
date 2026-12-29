using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Messages;

// Web: The form holds the recipient ID, anonymous name and message. The server supplies the
// signed-in sender's identity. The controller only requires the anonymous name when needed.
// Web: formulärets mottagar-ID, anonymt namn och meddelandetext (G11). Inloggad avsändares identitet hämtas från servern; det anonyma namnet krävs villkorligt i controllern.
public class SendMessageInputModel
{
    private string? _anonymousSenderName;
    private string _content = string.Empty;

    [Range(1, int.MaxValue)]
    public int RecipientProfileId { get; set; }

    // The setter trims the name as MVC binds the form, before Data Annotations check the length.
    // G11: Set trimmar namnet när MVC binder formuläret, innan Data Annotations validerar längden.
    [StringLength(100)]
    public string? AnonymousSenderName
    {
        get { return _anonymousSenderName; }
        set { _anonymousSenderName = value?.Trim(); }
    }

    // Show this to a signed-in visitor. The form must never set it.
    // G11: Visas för inloggad besökare och får aldrig bindas från formuläret.
    [BindNever]
    public string? SenderName { get; set; }

    // Trim the message the same way. Required and StringLength then check the trimmed text.
    // G11: Samma trimning för meddelandetexten. Required och StringLength kontrollerar sedan det trimmade värdet.
    [Required, StringLength(2000)]
    public string Content
    {
        get { return _content; }
        set { _content = value?.Trim() ?? string.Empty; }
    }
}
