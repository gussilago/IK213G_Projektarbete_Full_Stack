using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: The CV profile holds personal details, CV links and visibility. ApplicationUser handles
// sign-in. UserId links them one-to-one. IsPrivate starts as true to keep new profiles off public
// pages.
// Data: CV-profilen innehåller personuppgifter medan ApplicationUser sköter inloggningen.
// UserId kopplar dem en-till-en. IsPrivate är true från början för att nya profiler inte ska visas offentligt.
// G4b, G4c, G4d, G5, G6, G7, VG3: Profilens kontaktfält, CV-relationer och synlighet i en egen entitet från Identity-kontot.
public class Profile
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }

    [EmailAddress, StringLength(254)]
    public string? ContactEmail { get; set; }

    [Phone, StringLength(50)]
    public string? PhoneNumber { get; set; }

    public bool IsPrivate { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Methods/Teknik: EF links and Lazy Loading. virtual lets EF get the links when we first use
    // them. For example, profile.Skills gets skills the first time we read it while DbContext is
    // active.
    // TEKNIK EF-navigationer och lazy loading – virtual gör att EF kan hämta relationerna först när egenskaperna används.
    // Exempel: profile.Skills laddar kompetenserna vid första åtkomsten medan DbContext fortfarande är aktiv.
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public virtual ICollection<Education> Education { get; set; } = new List<Education>();
    public virtual ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    public virtual ICollection<ProjectMembership> ProjectMemberships { get; set; } = new List<ProjectMembership>();
    public virtual ProfileImage? ProfileImage { get; set; }
}
