using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// KRAV G13 VG3 – vyn får en lista av meddelanden efter Business kontroll av den aktiva mottagaren.
public class InboxViewModel
{
    public List<MessageDto> Messages { get; set; } = new();
}
