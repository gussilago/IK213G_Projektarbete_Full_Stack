using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// The confirmation view gets the message ID and details after Business checks the recipient. POST
// checks the owner again.
// VG4: Bekräftelsevyn får meddelandets ID och uppgifter först efter Business mottagarkontroll. Ägarskapet kontrolleras på nytt vid POST.
public class DeleteMessageViewModel
{
    public int? MessageId { get; set; }
    public MessageDto? Message { get; set; }
}
