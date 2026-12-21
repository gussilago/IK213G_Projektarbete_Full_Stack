using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: profilfrågor för CV, startsida och sökning. Tjänsterna väljer frågan efter affärsregel och kontrollerar åtkomst.
// KRAV G4b G4c G4d G5 G6 G7 VG3 – tydliga kontrakt för profiluppslag, CV-hämtning, bild och synlighet.
// TEKNIK gränssnitt – Business beror på kontraktet och kan använda repositoryt utan att känna till hur EF-frågan är skriven.
public interface IProfileRepository
{
    // Grunduppslag med profilens databas-ID utan synlighetskontroll. Navigationerna kan laddas när de används.
    Task<Profile?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    // Hämtar grunduppgifter genom Identity-kontots ID, utan synlighets- eller aktivitetskontroll.
    Task<Profile?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    // Hämtar grunduppgifter för ett aktivt konto via serverns userId, exempelvis för ägarskapskontroll.
    Task<Profile?> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    // Begränsat urval av aktiva offentliga profiler, även för inloggade besökare.
    Task<IReadOnlyList<Profile>> GetPublicAsync(int count, CancellationToken cancellationToken = default);

    // Hämtar grunduppgifter för synliga aktiva profiler. isAuthenticated härleds från aktiv serveridentitet.
    Task<IReadOnlyList<Profile>> GetVisibleAsync(bool isAuthenticated, CancellationToken cancellationToken = default);

    // Hämtar en aktiv, synlig profils grunduppgifter via ID, utan User-, Skills- eller bildnavigation.
    Task<Profile?> GetVisibleByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Hämtar en synlig aktiv profil och dess Skills, för utgångsprofilen vid likhetsmatchning.
    Task<Profile?> GetVisibleWithSkillsByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Hämtar synliga aktiva kandidater och Skills, med utgångsprofilens ID uteslutet i SQL.
    Task<IReadOnlyList<Profile>> GetVisibleWithSkillsAsync(int excludedProfileId, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Hämtar en aktiv, synlig profil med ändringsspårning. CV-relationerna laddas genom lazy loading vid åtkomst inom samma kontext.
    Task<Profile?> GetWithCvAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Kontrollerar bildförekomst per profil-ID utan att hämta bildens bytes.
    Task<bool> HasImageAsync(int profileId, CancellationToken cancellationToken = default);

    // Hämtar bildentiteten och dess bytes. Entiteten ska spåras av EF för att en befintlig bild ska kunna uppdateras.
    // Business måste först kontrollera profilens synlighet eller verifiera ägarskap vid ändring.
    Task<ProfileImage?> GetImageAsync(int profileId, CancellationToken cancellationToken = default);

    // Markerar en ny bild för infogning. En befintlig bild ändras via den spårade entiteten från GetImageAsync.
    // Business anropar IUnitOfWork.SaveChangesAsync efter behörighets- och innehållskontroll.
    void AddImage(ProfileImage image);

    // Kombinerar sökvillkor med synlighetsregler i databasfrågan.
    Task<IReadOnlyList<Profile>> SearchAsync(string? name, string? normalizedSkill, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Lägger till en profil i kontextens ändringsspårning.
    void Add(Profile profile);
}
