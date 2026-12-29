using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Profile;

// Web: Combines the contact form and separate CV and project lists. BindNever keeps the form from
// setting display fields and lists from the server. Copy only editable personal fields to
// ProfileEditDto.
// Web: kombinerar personformuläret (G4b/G6) med separata visningslistor för CV och projekt.
// BindNever hindrar formuläret från att tilldela serverns visningsfält och samlingar. Mappa endast personfält till ProfileEditDto.
// G4b, G4c, G4d, G6: Samma vy presenterar kontaktformulär och egna CV-listor, men endast formulärets redigerbara fält binds.
public class ProfileEditViewModel
{
    [BindNever]
    public int? ProfileId { get; set; }

    [BindNever]
    public bool HasProfileImage { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Address { get; set; }

    [EmailAddress, StringLength(254)]
    [Display(Name = "Contact email")]
    public string? ContactEmail { get; set; }

    [Phone, StringLength(50)]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    public bool IsPrivate { get; set; } = true;

    // Show the lists in their own sections. Separate actions change them.
    // Samlingarna visas i egna sektioner och ändras genom separata actions.
    [BindNever]
    public List<SkillDto> Skills { get; set; } = new();

    [BindNever]
    public List<EducationDto> Education { get; set; } = new();

    [BindNever]
    public List<ExperienceDto> Experiences { get; set; } = new();

    [BindNever]
    public List<ProjectSummaryDto> Projects { get; set; } = new();
}
