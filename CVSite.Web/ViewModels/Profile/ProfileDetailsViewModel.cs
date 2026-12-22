using CVSite.Business.DTOs;
using CVSite.Web.ViewModels.Messages;

namespace CVSite.Web.ViewModels.Profile;

// Web: CV-detaljsidans godkända DTO, redigeringsläge och eventuell besöksstatistik. Business styr åtkomst; CanEdit är bara presentation.
// KRAV G5 G6 G7 VG2 VG7 – sammanställer den synlighetskontrollerade modellen för ägare och besökare.
public class ProfileDetailsViewModel
{
    public ProfileDetailsDto Profile { get; set; } = new();
    // KRAV G5 VG2 VG7 – presentationsflagga för ägarens redigeringslänk, export och besöksantal. Controller och Business skyddar själva operationerna.
    public bool CanEdit { get; set; }

    // Besöksantalet fylls endast i ägarens detaljmodell.
    public int? VisitorCount { get; set; }

    // KRAV G11 – formulärets mottagare och visningsnamn fylls från serverns profiluppslag.
    public SendMessageInputModel MessageForm { get; set; } = new();
}
