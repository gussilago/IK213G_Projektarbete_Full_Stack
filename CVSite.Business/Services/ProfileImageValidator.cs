using System.Buffers.Binary;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CVSite.Business.DTOs;
using SkiaSharp;

namespace CVSite.Business.Services;

// Business: Checks the image size and makes sure the image can be read before saving it.
// Methods/Teknik: SkiaSharp reads the image formats we allow.
// Business: Kollar bildens storlek och att innehållet går att läsa innan vi sparar filen.
// Teknik: SkiaSharp läser de bildformat vi tillåter.
// G4d: Validerar profilbilder.
internal static class ProfileImageValidator
{
    private const int MaxImageSize = 5 * 1024 * 1024;
    private const long MaxImagePixels = 16_000_000;
    private const string InvalidImageMessage = "The selected file is not a valid JPEG, PNG or WebP image.";

    public static void Validate(ProfileImageDto image)
    {
        byte[] bytes = image.ImageData;
        if (bytes.Length == 0 || bytes.Length > MaxImageSize)
        {
            throw new ValidationException("Choose an image between 1 byte and 5 MB.");
        }

        // Only these three content types are allowed.
        // G4d: Endast dessa tre innehållstyper är tillåtna.
        var format = image.ContentType.ToLowerInvariant() switch
        {
            "image/jpeg" => SKEncodedImageFormat.Jpeg,
            "image/png" => SKEncodedImageFormat.Png,
            "image/webp" => SKEncodedImageFormat.Webp,
            _ => throw new ValidationException(InvalidImageMessage)
        };

        // Some readers can open a file even if part of it is missing. Check its structure first.
        // Vissa bildläsare kan läsa en fil även om en del saknas. Kontrollera filens struktur först.
        bool isComplete = format switch
        {
            SKEncodedImageFormat.Jpeg => HasCompleteJpeg(bytes),
            SKEncodedImageFormat.Png => HasCompletePng(bytes),
            _ => HasCompleteWebp(bytes)
        };
        if (!isComplete)
        {
            throw new ValidationException(InvalidImageMessage);
        }

        // SkiaSharp reads the format from the file itself. It must match the stated type.
        // SkiaSharp identifierar formatet från filens innehåll. Det måste matcha den angivna typen.
        using var stream = new MemoryStream(bytes, writable: false);
        using var codec = SKCodec.Create(stream);
        if (codec == null || codec.EncodedFormat != format)
        {
            throw new ValidationException(InvalidImageMessage);
        }

        // A small compressed file can hold many pixels. Limit the pixel count before decoding.
        // En liten komprimerad fil kan innehålla många pixlar. Begränsa pixelantalet före avkodning.
        long pixelCount = (long)codec.Info.Width * codec.Info.Height;
        if (codec.Info.Width <= 0 || codec.Info.Height <= 0 || pixelCount > MaxImagePixels)
        {
            throw new ValidationException("Choose an image with at most 16 megapixels.");
        }

        // Try to read the image data. Save the original file only if it can be read.
        // G4d: Försök läsa bilddatan. Resultatet måste vara lyckat innan originalfilen får sparas.
        if (codec.GetPixels(out _) != SKCodecResult.Success)
        {
            throw new ValidationException(InvalidImageMessage);
        }
    }

    // Read each block's length and make sure it fits, including padding.
    // Läs varje blocks längd och kontrollera att det ryms, inklusive utfyllnad.
    private static bool HasCompleteWebp(byte[] bytes)
    {
        // The RIFF header gives the size of the file after the first eight bytes.
        // WebP:s RIFF-header anger antalet bytes i filen efter de första åtta bytesen.
        if (bytes.Length < 20 || BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(4)) != bytes.Length - 8)
        {
            return false;
        }

        // Each block has four bytes for the name and four for the length.
        // Varje block har fyra bytes för namnet och fyra för längden.
        int position = 12;
        while (bytes.Length - position >= 8)
        {
            long length = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(position + 4));
            long next = position + 8L + length + length % 2;
            if (next > bytes.Length)
            {
                return false;
            }
            position = (int)next;
        }
        return position == bytes.Length;
    }

    // Read lengths in the byte order PNG uses. The file must finish with an empty IEND block.
    // Läs längderna i PNG-formatets byteordning. Filen måste sluta med ett tomt IEND-block.
    private static bool HasCompletePng(byte[] bytes)
    {
        if (bytes.Length < 45)
        {
            return false;
        }

        // Skip the signature. Each block adds twelve bytes for length, name and checksum.
        // Hoppa över signaturen. Varje block har tolv extra bytes för längd, namn och kontrollsumma.
        int position = 8;
        while (bytes.Length - position >= 12)
        {
            long length = BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(position));
            long next = position + 12L + length;
            if (next > bytes.Length)
            {
                return false;
            }
            if (Encoding.ASCII.GetString(bytes, position + 4, 4) == "IEND")
            {
                return length == 0 && next == bytes.Length;
            }
            position = (int)next;
        }
        return false;
    }

    // Check the end marker and the segments before the compressed image starts.
    // Kontrollera slutmarkeringen och avsnitten före den komprimerade bilden.
    private static bool HasCompleteJpeg(byte[] bytes)
    {
        const byte markerStart = 0xff;
        const byte endOfImage = 0xd9;
        const byte startOfScan = 0xda;

        int end = bytes.Length - 2;
        if (bytes.Length < 12 || bytes[end] != markerStart || bytes[end + 1] != endOfImage)
        {
            return false;
        }

        // Skip the start marker. A segment marker can have extra 0xff bytes before its code.
        // Hoppa över startmarkeringen. En avsnittsmarkering kan ha extra 0xff-bytes före sin kod.
        int position = 2;
        while (position < bytes.Length - 4)
        {
            if (bytes[position] != markerStart)
            {
                return false;
            }
            while (position < bytes.Length && bytes[position] == markerStart)
            {
                position++;
            }
            if (bytes.Length - position < 3)
            {
                return false;
            }

            byte marker = bytes[position];
            position++;
            int length = BinaryPrimitives.ReadUInt16BigEndian(bytes.AsSpan(position));
            if (length < 2 || length > bytes.Length - position)
            {
                return false;
            }
            position += length;
            if (marker == startOfScan)
            {
                return length >= 6 && position < end;
            }
        }
        return false;
    }
}
