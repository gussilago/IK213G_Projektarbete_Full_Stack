using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Messages;

// Web: formulärets mottagar-ID, anonymt namn och meddelandetext (G11). Inloggad avsändares identitet hämtas från servern; det anonyma namnet krävs villkorligt i controllern.
public class SendMessageInputModel
{
    private string? _anonymousSenderName;
    private string _content = string.Empty;

    [Range(1, int.MaxValue)]
    public int RecipientProfileId { get; set; }

    // KRAV G11 – set trimmar namnet när MVC binder formuläret, innan Data Annotations validerar längden.
    [StringLength(100)]
    public string? AnonymousSenderName
    {
        get { return _anonymousSenderName; }
        set { _anonymousSenderName = value?.Trim(); }
    }

    // KRAV G11 – visas för inloggad besökare och får aldrig bindas från formuläret.
    [BindNever]
    public string? SenderName { get; set; }

    // KRAV G11 – samma trimning för meddelandetexten. Required och StringLength kontrollerar sedan det trimmade värdet.
    [Required, StringLength(2000)]
    public string Content
    {
        get { return _content; }
        set { _content = value?.Trim() ?? string.Empty; }
    }
}
