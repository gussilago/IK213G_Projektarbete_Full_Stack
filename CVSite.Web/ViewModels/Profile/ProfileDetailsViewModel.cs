using CVSite.Business.DTOs;
using CVSite.Web.ViewModels.Messages;

namespace CVSite.Web.ViewModels.Profile;

// Web: Holds the allowed CV details, edit mode and possible visit count for the owner and
// visitors. Business controls access. CanEdit only controls what the page shows.
// Web: CV-detaljsidans godkända DTO, redigeringsläge och eventuell besöksstatistik. Business styr åtkomst; CanEdit är bara presentation.
// G5, G6, G7, VG2, VG7: Sammanställer den synlighetskontrollerade modellen för ägare och besökare.
public class ProfileDetailsViewModel
{
    public ProfileDetailsDto Profile { get; set; } = new();
    // This flag shows the edit link, export and visit count to the owner. The controller and
    // Business protect the actions themselves.
    // G5, VG2, VG7: Presentationsflagga för ägarens redigeringslänk, export och besöksantal. Controller och Business skyddar själva operationerna.
    public bool CanEdit { get; set; }

    // The visit count is filled in only for the owner's details page.
    // Besöksantalet fylls endast i ägarens detaljmodell.
    public int? VisitorCount { get; set; }

    // The server fills in the form recipient and display name from the profiles it looked up.
    // G11: Formulärets mottagare och visningsnamn fylls från serverns profiluppslag.
    public SendMessageInputModel MessageForm { get; set; } = new();
}
