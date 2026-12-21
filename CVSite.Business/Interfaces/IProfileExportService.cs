using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: förbereder export av uttryckligen tillåtna CV-uppgifter; Web ansvarar för själva filsvaret.
// KRAV VG7 – två tydliga operationer: hämta ägarens exportdata och serialisera den till XML.
public interface IProfileExportService
{
    // VG7: hämtar aktuell användares CV och egna skapade projekt.
    Task<ProfileExportDto> CreateExportAsync(string userId, CancellationToken cancellationToken = default);

    // VG7: serialiserar den avgränsade DTO:n till XML-bytes.
    byte[] Serialize(ProfileExportDto export);
}
