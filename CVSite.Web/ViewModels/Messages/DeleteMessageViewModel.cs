using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// Web: återanvändbar bekräftelsevy för VG4. MessageId anger begärd post, och Message är valfritt tills en behörig inkorgspost har hämtats.
public class DeleteMessageViewModel
{
    public int? MessageId { get; set; }
    public MessageDto? Message { get; set; }
}
