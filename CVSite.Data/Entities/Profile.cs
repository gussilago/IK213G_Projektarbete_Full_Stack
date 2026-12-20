using System.ComponentModel.DataAnnotations;

namespace CVSite.Data.Entities;

// Data: CV-profilen innehåller personuppgifter medan ApplicationUser sköter inloggningen.
// UserId kopplar dem en-till-en. IsPrivate är true från början för att nya profiler inte ska visas offentligt.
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

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Skill> Skills { get; set; } = new List<Skill>();
    public ICollection<Education> Education { get; set; } = new List<Education>();
    public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
    public ICollection<ProjectMembership> ProjectMemberships { get; set; } = new List<ProjectMembership>();
    public ProfileImage? ProfileImage { get; set; }
}
