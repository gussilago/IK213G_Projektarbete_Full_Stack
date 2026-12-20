using CVSite.Data.Entities;

namespace CVSite.Data.Queries;

// Data: två återanvändbara LINQ-filter för åtkomst till profiler. IQueryable innebär att EF kan
// bygga vidare på frågan och översätta filtret till SQL innan data hämtas.
// Parametern this gör att filtret kan anropas direkt på en profilfråga, som Context.Profiles.PublicProfiles().
public static class ProfileQueries
{
    // Startsidan använder alltid detta filter, även när besökaren är inloggad.
    public static IQueryable<Profile> PublicProfiles(this IQueryable<Profile> profiles)
    {
        return profiles.Where(profile => profile.User.IsActive && !profile.IsPrivate);
    }

    // isAuthenticated ska härledas från en aktiv autentiserad serveridentitet i Business/Web, aldrig från klientens indata.
    // Ägarskap kontrolleras separat genom Profile.UserId. User.IsActive ingår i SQL-filtret utan att User behöver laddas.
    // En avaktiverad profil blir aldrig synlig här.
    public static IQueryable<Profile> VisibleTo(this IQueryable<Profile> profiles, bool isAuthenticated)
    {
        return profiles.Where(profile => profile.User.IsActive && (isAuthenticated || !profile.IsPrivate));
    }
}
