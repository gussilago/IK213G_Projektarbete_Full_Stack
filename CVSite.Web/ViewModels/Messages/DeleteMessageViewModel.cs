using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// KRAV VG4 – bekräftelsevyn får meddelandets ID och uppgifter först efter Business mottagarkontroll. Ägarskapet kontrolleras på nytt vid POST.
public class DeleteMessageViewModel
{
    public int? MessageId { get; set; }
    public MessageDto? Message { get; set; }
}
