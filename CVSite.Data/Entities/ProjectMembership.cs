namespace CVSite.Data.Entities;

// Data: kopplingstabell för många-till-många mellan Project och Profile (G4e, G10).
// Projekt-ID och profil-ID bildar tillsammans primärnyckeln, så samma person inte kan ingå i ett projekt två gånger.
// KRAV G5 G7 – CV:t följer medlemskapets Project-navigation för listan över projekt som personen valt att ingå i.
public class ProjectMembership
{
    public int ProjectId { get; set; }
    public int ProfileId { get; set; }
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

    public virtual Project Project { get; set; } = null!;
    public virtual Profile Profile { get; set; } = null!;
}
