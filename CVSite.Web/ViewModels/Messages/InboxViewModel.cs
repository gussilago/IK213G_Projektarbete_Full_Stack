using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// The view gets the messages after Business checks the active recipient.
// G13, VG3: Vyn får en lista av meddelanden efter Business kontroll av den aktiva mottagaren.
public class InboxViewModel
{
    public List<MessageDto> Messages { get; set; } = new();
}
