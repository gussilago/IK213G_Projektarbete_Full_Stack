using CVSite.Business.DTOs;

namespace CVSite.Business.Interfaces;

// Business: Gets the allowed CV data and turns it into XML. Web sends the file to the user.
// Business: förbereder export av uttryckligen tillåtna CV-uppgifter; Web ansvarar för själva filsvaret.
// VG7: Två tydliga operationer: hämta ägarens exportdata och serialisera den till XML.
public interface IProfileExportService
{
    // Gets the owner's CV, any profile picture, the projects they created and their memberships.
    // VG7: Hämtar det egna CV:t, en eventuell profilbild och både skapade projekt och projektmedlemskap.
    Task<ProfileExportDto> CreateExportAsync(string userId, CancellationToken cancellationToken = default);

    // Turns the DTO with the allowed fields into XML bytes.
    // VG7: Serialiserar den avgränsade DTO:n till XML-bytes.
    byte[] Serialize(ProfileExportDto export);
}
