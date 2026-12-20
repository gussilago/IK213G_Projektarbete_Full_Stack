using CVSite.Business.DTOs;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CVSite.Web.Models;

// Web: fiktiva DTO-exempel för layoutgranskning. Preview-data skapas per anrop och läses aldrig ur databasen.
// Prepare kräver både Development och preview=true så att verkliga konton och Production inte påverkas.
// TODO: När Business-tjänsterna anslutits, ta bort respektive preview-anrop och slutligen hela hjälparen före examination.
public static class DevelopmentPreviewData
{
    public static bool Prepare(IWebHostEnvironment environment, bool requested, ViewDataDictionary viewData, string notice)
    {
        // Båda villkoren krävs. IsDemo används av Razor för preview-länkar och SkeletonNotice visas i layouten.
        var enabled = environment.IsDevelopment() && requested;
        viewData["IsDemo"] = enabled;
        if (enabled)
        {
            viewData["SkeletonNotice"] = "Development demonstration. All displayed sample data is synthetic. Application features are not connected.";
        }
        else
        {
            viewData["SkeletonNotice"] = notice;
        }
        return enabled;
    }

    public static List<ProfileSummaryDto> Profiles()
    {
        // De här två profilerna är fiktiva visningsobjekt, oberoende av den persistenta seeder-datamängden.
        return new List<ProfileSummaryDto>
        {
            new() { Id = 1, FirstName = "Alex", LastName = "Example" },
            new() { Id = 2, FirstName = "Morgan", LastName = "Sample" }
        };
    }

    public static List<ProjectSummaryDto> Projects()
    {
        // Projektens fasta datum visar hur översikter och senaste projektet kommer att se ut.
        return new List<ProjectSummaryDto>
        {
            new() { Id = 1, Title = "Campus resource directory", Description = "A student project for organising shared study resources and course materials.", CreatedAtUtc = new DateTime(2026, 9, 15, 0, 0, 0, DateTimeKind.Utc) },
            new() { Id = 2, Title = "Accessible event guide", Description = "A prototype for presenting accessible information about university events.", CreatedAtUtc = new DateTime(2026, 8, 24, 0, 0, 0, DateTimeKind.Utc) }
        };
    }

    public static ProfileDetailsDto ProfileDetails(int? id = null, bool isOwner = false)
    {
        // Bygg ett CV från den syntetiska översiktsprofilen. Samma detaljmodell används för ägare och besökare; isOwner illustrerar privat profil i preview.
        var profiles = Profiles();
        var profile = profiles.FirstOrDefault(item => item.Id == id);
        if (profile is null)
        {
            profile = profiles[0];
        }
        profile.IsPrivate = isOwner;
        return new ProfileDetailsDto
        {
            Profile = profile,
            Address = "Example campus, Örebro",
            ContactEmail = "student@example.invalid",
            Skills = new List<SkillDto>
            {
                new() { Id = 1, Name = "C#" },
                new() { Id = 2, Name = "SQL" },
                new() { Id = 3, Name = "Requirements analysis" }
            },
            Education = new List<EducationDto>
            {
                new() { Id = 1, Institution = "Example University", Qualification = "Information systems", Description = "Coursework in databases, web development and system design.", StartDate = new DateTime(2024, 9, 1) }
            },
            Experiences = new List<ExperienceDto>
            {
                new() { Id = 1, Employer = "Example organisation", Position = "Student project assistant", Description = "Supported planning and documentation for a small development project.", StartDate = new DateTime(2025, 6, 1), EndDate = new DateTime(2025, 8, 31) }
            },
            Projects = new List<ProjectSummaryDto> { Projects()[0] }
        };
    }

    public static List<MessageDto> Messages()
    {
        // Två visningsmeddelanden med olästa/lästa värden. Inget skickas eller sparas.
        return new List<MessageDto>
        {
            new() { Id = 1, SenderName = "Demo visitor", Content = "I would like to know more about the project described in your CV.", SentAtUtc = new DateTime(2026, 10, 5, 10, 30, 0, DateTimeKind.Utc) },
            new() { Id = 2, SenderName = "Demo colleague", Content = "Thank you for sharing your project experience.", SentAtUtc = new DateTime(2026, 10, 2, 14, 0, 0, DateTimeKind.Utc), ReadAtUtc = new DateTime(2026, 10, 2, 15, 0, 0, DateTimeKind.Utc) }
        };
    }
}
