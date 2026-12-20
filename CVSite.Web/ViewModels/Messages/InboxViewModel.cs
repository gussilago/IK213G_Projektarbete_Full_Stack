using CVSite.Business.DTOs;

namespace CVSite.Web.ViewModels.Messages;

// Web: lista av mottagna MessageDto-objekt. Business måste kontrollera mottagaren innan listan lämnas till vyn.
public class InboxViewModel
{
    public List<MessageDto> Messages { get; set; } = new();
}
