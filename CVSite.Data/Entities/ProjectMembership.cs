namespace CVSite.Data.Entities;

// Data: kopplingstabell för många-till-många mellan Project och Profile (G4e, G10).
// Projekt-ID och profil-ID bildar tillsammans primärnyckeln, så samma person inte kan ingå i ett projekt två gånger.
public class ProjectMembership
{
    public int ProjectId { get; set; }
    public int ProfileId { get; set; }
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
    public Profile Profile { get; set; } = null!;
}
