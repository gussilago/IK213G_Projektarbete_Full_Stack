using CVSite.Data.Entities;

namespace CVSite.Data.Queries;

// Data: två återanvändbara LINQ-filter för åtkomst till profiler. IQueryable innebär att EF kan
// bygga vidare på frågan och översätta filtret till SQL innan data hämtas.
// Parametern this gör att filtret kan anropas direkt på en profilfråga, som Context.Profiles.PublicProfiles().
// KRAV G1 G6 G7 G10 G12 VG3 – gemensam SQL-översättbar synlighetsregel för CV, bilder, startsida, sökningar och deltagarlistor.
public static class ProfileQueries
{
    // Startsidan använder alltid detta filter, även när besökaren är inloggad.
    // KRAV G1 G6 – startsidan återanvänder VisibleTo(false) även när besökaren är inloggad, eftersom privata profiler inte ska listas där.
    public static IQueryable<Profile> PublicProfiles(this IQueryable<Profile> profiles)
    {
        return profiles.VisibleTo(false);
    }

    // isAuthenticated ska härledas från en aktiv autentiserad serveridentitet i Business/Web, aldrig från klientens indata.
    // Ägarskap kontrolleras separat genom Profile.UserId. User.IsActive ingår i SQL-filtret utan att User behöver laddas.
    // En avaktiverad profil blir aldrig synlig här.
    // KRAV G6 G7 VG3 – aktivt konto krävs alltid. Privat profil kräver autentisering. IQueryable gör att filtret kombineras med andra SQL-villkor före hämtning.
    public static IQueryable<Profile> VisibleTo(this IQueryable<Profile> profiles, bool isAuthenticated)
    {
        return profiles.Where(profile => profile.User.IsActive && (isAuthenticated || !profile.IsPrivate));
    }
}
