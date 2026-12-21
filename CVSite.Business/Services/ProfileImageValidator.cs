using System.ComponentModel.DataAnnotations;
using CVSite.Business.DTOs;
using SkiaSharp;

namespace CVSite.Business.Services;

// KRAV G4d – kontrollera bildens storlek, faktiska format och läsbarhet på servern.
// SkiaSharp är ett NuGet-bibliotek som tolkar bildformaten åt oss.
internal static class ProfileImageValidator
{
    private const int MaxImageSize = 5 * 1024 * 1024;
    private const long MaxImagePixels = 16_000_000;
    private const string InvalidImageMessage = "The selected file is not a valid JPEG, PNG or WebP image.";

    public static void Validate(ProfileImageDto image)
    {
        if (image.ImageData.Length == 0 || image.ImageData.Length > MaxImageSize)
        {
            throw new ValidationException("Choose an image between 1 byte and 5 MB.");
        }

        // KRAV G4d – endast dessa tre innehållstyper är tillåtna.
        SKEncodedImageFormat expectedFormat;
        switch (image.ContentType.ToLowerInvariant())
        {
            case "image/jpeg":
                expectedFormat = SKEncodedImageFormat.Jpeg;
                break;
            case "image/png":
                expectedFormat = SKEncodedImageFormat.Png;
                break;
            case "image/webp":
                expectedFormat = SKEncodedImageFormat.Webp;
                break;
            default:
                throw new ValidationException(InvalidImageMessage);
        }

        // Vissa bildläsare kan avkoda bilddatan trots att slutet av filen saknas. Kontrollera att filen är komplett.
        if (!HasCompleteFile(image.ImageData, expectedFormat))
        {
            throw new ValidationException(InvalidImageMessage);
        }

        // SkiaSharp identifierar formatet från filens innehåll. Det måste matcha den angivna typen.
        using var stream = new MemoryStream(image.ImageData, writable: false);
        using var codec = SKCodec.Create(stream);
        if (codec == null || codec.EncodedFormat != expectedFormat)
        {
            throw new ValidationException(InvalidImageMessage);
        }

        // En liten komprimerad fil kan innehålla många pixlar. Begränsa pixelantalet före avkodning.
        long pixelCount = (long)codec.Info.Width * codec.Info.Height;
        if (codec.Info.Width <= 0 || codec.Info.Height <= 0 || pixelCount > MaxImagePixels)
        {
            throw new ValidationException("Choose an image with at most 16 megapixels.");
        }

        // KRAV G4d – försök läsa bilddatan. Resultatet måste vara lyckat innan originalfilen får sparas.
        if (codec.GetPixels(out _) != SKCodecResult.Success)
        {
            throw new ValidationException(InvalidImageMessage);
        }
    }

    // KRAV G4d – kontrollera att filens avsnitt ryms i filen. SkiaSharp sköter bildformatet och avkodningen.
    private static bool HasCompleteFile(byte[] bytes, SKEncodedImageFormat format)
    {
        if (format == SKEncodedImageFormat.Jpeg)
        {
            return HasCompleteJpeg(bytes);
        }
        if (format == SKEncodedImageFormat.Png)
        {
            return HasCompletePng(bytes);
        }

        // WebP:s RIFF-header anger antalet bytes i filen efter de första åtta bytesen.
        if (bytes.Length < 20)
        {
            return false;
        }
        using var reader = new BinaryReader(new MemoryStream(bytes, writable: false));
        var stream = reader.BaseStream;
        stream.Position = 4;
        if (reader.ReadUInt32() != stream.Length - 8)
        {
            return false;
        }

        // Kontrollera att alla deklarerade block och deras utfyllnad ligger inom filen.
        stream.Position = 12;
        while (stream.Length - stream.Position >= 8)
        {
            reader.ReadBytes(4); // Hoppa över blocknamnet.
            long length = reader.ReadUInt32();
            long nextBlock = stream.Position + length + length % 2;
            if (nextBlock > stream.Length)
            {
                return false;
            }
            stream.Position = nextBlock;
        }
        return stream.Position == stream.Length;
    }

    private static bool HasCompletePng(byte[] bytes)
    {
        // Varje PNG-block har en deklarerad längd. IEND ska vara det sista blocket.
        if (bytes.Length < 45)
        {
            return false;
        }
        using var reader = new BinaryReader(new MemoryStream(bytes, writable: false));
        var stream = reader.BaseStream;
        stream.Position = 8; // Hoppa över PNG-signaturen.
        while (stream.Length - stream.Position >= 12)
        {
            long length = ReadBigEndian(reader, 4);
            string block = System.Text.Encoding.ASCII.GetString(reader.ReadBytes(4));
            long nextBlock = stream.Position + length + 4; // Fyra bytes för kontrollsumman.
            if (nextBlock > stream.Length)
            {
                return false;
            }
            stream.Position = nextBlock;
            if (block == "IEND")
            {
                return length == 0 && stream.Position == stream.Length;
            }
        }
        return false;
    }

    private static bool HasCompleteJpeg(byte[] bytes)
    {
        // JPEG ska avslutas med en fast markering. Kontrollera segmentens längder före bilddatan.
        int end = bytes.Length - 2;
        if (bytes.Length < 12 || bytes[end] != 255 || bytes[end + 1] != 217)
        {
            return false;
        }
        using var reader = new BinaryReader(new MemoryStream(bytes, writable: false));
        var stream = reader.BaseStream;
        stream.Position = 2; // Hoppa över JPEG:s startmarkering.
        while (stream.Position < stream.Length - 4)
        {
            if (reader.ReadByte() != 255)
            {
                return false;
            }
            byte marker = reader.ReadByte();
            while (marker == 255 && stream.Position < stream.Length)
            {
                marker = reader.ReadByte();
            }
            if (stream.Length - stream.Position < 2)
            {
                return false;
            }

            long length = ReadBigEndian(reader, 2);
            long nextSegment = stream.Position + length - 2;
            if (length < 2 || nextSegment > stream.Length)
            {
                return false;
            }
            if (marker == 218) // Här börjar den komprimerade bilddatan.
            {
                return length >= 6 && nextSegment < end;
            }
            stream.Position = nextSegment;
        }
        return false;
    }

    // PNG och JPEG lagrar längder med den mest betydande byten först.
    private static long ReadBigEndian(BinaryReader reader, int byteCount)
    {
        long value = 0;
        for (int i = 0; i < byteCount; i++)
        {
            value = value * 256 + reader.ReadByte();
        }
        return value;
    }
}
