using CVSite.Data.Entities;

namespace CVSite.Data.Queries;

// Data: Two reusable LINQ filters for profile access. IQueryable lets EF add to the query and turn
// it into SQL before fetching data. The this parameter lets us call the filter on a query, as in
// Context.Profiles.PublicProfiles(). CVs, pictures, the home page, searches and member lists can
// share the rule.
// Data: två återanvändbara LINQ-filter för åtkomst till profiler. IQueryable innebär att EF kan
// bygga vidare på frågan och översätta filtret till SQL innan data hämtas.
// Parametern this gör att filtret kan anropas direkt på en profilfråga, som Context.Profiles.PublicProfiles().
// G1, G6, G7, G10, G12, VG3: Gemensam SQL-översättbar synlighetsregel för CV, bilder, startsida, sökningar och deltagarlistor.
public static class ProfileQueries
{
    // The home page uses VisibleTo(false) even when the visitor is signed in, so it only shows
    // public profiles.
    // Startsidan använder alltid detta filter, även när besökaren är inloggad.
    // G1, G6: Startsidan återanvänder VisibleTo(false) även när besökaren är inloggad, eftersom privata profiler inte ska listas där.
    public static IQueryable<Profile> PublicProfiles(this IQueryable<Profile> profiles)
    {
        return profiles.VisibleTo(false);
    }

    // Business or Web gets isAuthenticated from an active signed-in account on the server. Client
    // input does not set it. Check ownership separately through Profile.UserId. SQL checks
    // User.IsActive without loading User. Deactivated profiles are always hidden and private
    // profiles require sign-in. IQueryable combines the filter with other SQL rules before reading
    // rows.
    // isAuthenticated ska härledas från en aktiv autentiserad serveridentitet i Business/Web, aldrig från klientens indata.
    // Ägarskap kontrolleras separat genom Profile.UserId. User.IsActive ingår i SQL-filtret utan att User behöver laddas.
    // En avaktiverad profil blir aldrig synlig här.
    // G6, G7, VG3: Aktivt konto krävs alltid. Privat profil kräver autentisering. IQueryable gör att filtret kombineras med andra SQL-villkor före hämtning.
    public static IQueryable<Profile> VisibleTo(this IQueryable<Profile> profiles, bool isAuthenticated)
    {
        return profiles.Where(profile => profile.User.IsActive && (isAuthenticated || !profile.IsPrivate));
    }
}
