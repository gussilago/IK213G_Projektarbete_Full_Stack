using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CVSite.Web.ViewModels.Profile;

// Web: The multipart form takes only a picture file. The server fills the display fields. The
// model checks the size and file details before reading bytes. Business checks what is actually in
// the file.
// Web: multipart-formulär och preliminär validering av profilbild (G4d). Servern fyller visningsfält och bindning tar bara emot bilden. Business kontrollerar också filens faktiska innehåll.
// G4d: Serverns formulärmodell kontrollerar att en vald fil har tillåten storlek och metadata innan bytes läses.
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

    // Yield return gives MVC errors for the Image field. The model first checks the extension and
    // MIME type. Business checks the bytes.
    // G4d: Yield return ger MVC valideringsfel för Image-fältet. Filextension och MIME-typ är första kontrollen; Business granskar själva bytesen.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Required shows an error when the file is missing. The other checks need a file, so leave
        // the method early if there is none.
        // Required ger fel när fil saknas. Övrig kontroll behöver en vald fil, därför avslutas metoden tidigt om den saknas.
        if (Image is null)
        {
            yield break;
        }

        // A separate size rule helps reject empty files and files that are too large.
        // En separat storleksregel minskar risken för tomma eller onödigt stora filer.
        if (Image.Length <= 0 || Image.Length > MaxImageSizeBytes)
        {
            yield return new ValidationResult("Choose an image between 1 byte and 5 MB.", new[] { nameof(Image) });
        }

        // This is the first format check. Business checks the format against the file contents.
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
