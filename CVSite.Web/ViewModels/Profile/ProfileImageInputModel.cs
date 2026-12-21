using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Profile;

// Web: multipart-formulär och preliminär validering av profilbild (G4d). Servern fyller visningsfält och bindning tar bara emot bilden. Business kontrollerar också filens faktiska innehåll.
// KRAV G4d – serverns formulärmodell kontrollerar att en vald fil har tillåten storlek och metadata innan bytes läses.
public class ProfileImageInputModel : IValidatableObject
{
    public const long MaxImageSizeBytes = 5 * 1024 * 1024;

    [BindNever]
    public int? ProfileId { get; set; }

    [BindNever]
    public bool HasProfileImage { get; set; }

    [Required]
    [Display(Name = "Profile picture")]
    public IFormFile? Image { get; set; }

    // KRAV G4d – yield return ger MVC valideringsfel för Image-fältet. Filextension och MIME-typ är första kontrollen; Business granskar själva bytesen.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Required ger fel när fil saknas. Övrig kontroll behöver en vald fil, därför avslutas metoden tidigt om den saknas.
        if (Image is null)
        {
            yield break;
        }

        // En separat storleksregel minskar risken för tomma eller onödigt stora filer.
        if (Image.Length <= 0 || Image.Length > MaxImageSizeBytes)
        {
            yield return new ValidationResult("Choose an image between 1 byte and 5 MB.", new[] { nameof(Image) });
        }

        // Första formatkontroll. Business bekräftar filformatet mot det faktiska filinnehållet.
        var extension = Path.GetExtension(Image.FileName).ToLowerInvariant();
        string? expectedContentType = null;
        switch (extension)
        {
            case ".jpg":
            case ".jpeg":
                expectedContentType = "image/jpeg";
                break;
            case ".png":
                expectedContentType = "image/png";
                break;
            case ".webp":
                expectedContentType = "image/webp";
                break;
        }

        if (expectedContentType is null ||
            !string.Equals(Image.ContentType, expectedContentType, StringComparison.OrdinalIgnoreCase))
        {
            yield return new ValidationResult("Choose a JPEG, PNG or WebP image with a matching file type.", new[] { nameof(Image) });
        }
    }
}
