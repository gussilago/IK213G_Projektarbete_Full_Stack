using CVSite.Data.Entities;

namespace CVSite.Data.Interfaces;

// Data: Defines profile queries for CVs, images, the home page and search. Services pick the query
// and check access.
// Methods/Teknik: Business uses the repository interface without knowing how the EF query is
// written.
// Data: profilfrågor för CV, startsida och sökning. Tjänsterna väljer frågan efter affärsregel och kontrollerar åtkomst.
// G4b, G4c, G4d, G5, G6, G7, VG3: Tydliga kontrakt för profiluppslag, CV-hämtning, bild och synlighet.
// TEKNIK gränssnitt – Business beror på kontraktet och kan använda repositoryt utan att känna till hur EF-frågan är skriven.
public interface IProfileRepository
{
    // Gets basic data for an active account using the server's userId, for example to check
    // ownership.
    // Hämtar grunduppgifter för ett aktivt konto via serverns userId, exempelvis för ägarskapskontroll.
    Task<Profile?> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default);

    // Gets a limited set of active public profiles, even for signed-in visitors.
    // Begränsat urval av aktiva offentliga profiler, även för inloggade besökare.
    Task<IReadOnlyList<Profile>> GetPublicAsync(int count, CancellationToken cancellationToken = default);

    // Gets basic data for an active, visible profile by ID without loading User, Skills or the
    // picture link.
    // Hämtar en aktiv, synlig profils grunduppgifter via ID, utan User-, Skills- eller bildnavigation.
    Task<Profile?> GetVisibleByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Gets the visible, active starting profile and its Skills for the similarity check.
    // Hämtar en synlig aktiv profil och dess Skills, för utgångsprofilen vid likhetsmatchning.
    Task<Profile?> GetVisibleWithSkillsByIdAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Gets visible, active candidates and their Skills. SQL leaves out the starting profile.
    // Hämtar synliga aktiva kandidater och Skills, med utgångsprofilens ID uteslutet i SQL.
    Task<IReadOnlyList<Profile>> GetVisibleWithSkillsAsync(int excludedProfileId, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Gets an active, visible profile and tracks its changes. Lazy Loading gets the CV links when
    // used within the same context.
    // Hämtar en aktiv, synlig profil med ändringsspårning. CV-relationerna laddas genom lazy loading vid åtkomst inom samma kontext.
    Task<Profile?> GetWithCvAsync(int id, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Checks if a profile has a picture without getting the bytes.
    // Kontrollerar bildförekomst per profil-ID utan att hämta bildens bytes.
    Task<bool> HasImageAsync(int profileId, CancellationToken cancellationToken = default);

    // Gets the picture and its bytes. EF tracks the entity so an existing picture can be updated.
    // Business checks visibility before reading it and ownership before updating it.
    // Hämtar bildentiteten och dess bytes. Entiteten ska spåras av EF för att en befintlig bild ska kunna uppdateras.
    // Business måste först kontrollera profilens synlighet eller verifiera ägarskap vid ändring.
    Task<ProfileImage?> GetImageAsync(int profileId, CancellationToken cancellationToken = default);

    // Marks a new picture to be added. To replace one, use the tracked entity from GetImageAsync.
    // Business calls IUnitOfWork.SaveChangesAsync after checking access and content.
    // Markerar en ny bild för infogning. En befintlig bild ändras via den spårade entiteten från GetImageAsync.
    // Business anropar IUnitOfWork.SaveChangesAsync efter behörighets- och innehållskontroll.
    void AddImage(ProfileImage image);

    // Combines search and visibility rules in the database query.
    // Kombinerar sökvillkor med synlighetsregler i databasfrågan.
    Task<IReadOnlyList<Profile>> SearchAsync(string? name, string? normalizedSkill, bool isAuthenticated, CancellationToken cancellationToken = default);

    // Adds a profile to the context's change tracking.
    // Lägger till en profil i kontextens ändringsspårning.
    void Add(Profile profile);
}
