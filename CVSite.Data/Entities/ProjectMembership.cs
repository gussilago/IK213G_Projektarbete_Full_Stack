namespace CVSite.Data.Entities;

// Data: Many-to-many link table between Project and Profile. The two IDs form the primary key, so
// a person can only join a project once. The CV follows Project from each membership to list the
// projects they joined.
// Data: kopplingstabell för många-till-många mellan Project och Profile (G4e, G10).
// Projekt-ID och profil-ID bildar tillsammans primärnyckeln, så samma person inte kan ingå i ett projekt två gånger.
// G5, G7: CV:t följer medlemskapets Project-navigation för listan över projekt som personen valt att ingå i.
public class ProjectMembership
{
    public int ProjectId { get; set; }
    public int ProfileId { get; set; }
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

    public virtual Project Project { get; set; } = null!;
    public virtual Profile Profile { get; set; } = null!;
}
