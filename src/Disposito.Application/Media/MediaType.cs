using System.Text;

namespace Disposito.Application.Media;

/// <summary>
/// Type of a picture or video
/// </summary>
public record MediaType(string ContentType, string Extension)
{
    private const int HeaderLength = 64;

    /// <summary>
    /// Finds the type of a file from its first bytes, as the name and content type sent by the client can be anything
    /// </summary>
    /// <param name="content">Content of the file, set back to its start afterwards</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Type of the file, or null if it is neither a picture nor a video</returns>
    public static async Task<MediaType?> Detect(Stream content, CancellationToken ct)
    {
        var buffer = new byte[HeaderLength];

        content.Position = 0;
        var length = await content.ReadAtLeastAsync(buffer, HeaderLength, false, ct);
        content.Position = 0;

        return Detect(buffer.AsSpan(0, length));
    }

    private static MediaType? Detect(ReadOnlySpan<byte> header)
    {
        /* Pictures */
        if (header.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
            return new MediaType("image/jpeg", ".jpg");

        if (header.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]))
            return new MediaType("image/png", ".png");

        if (header.StartsWith("GIF87a"u8) || header.StartsWith("GIF89a"u8))
            return new MediaType("image/gif", ".gif");

        /* Containers shared by pictures and videos, or by videos and other files */
        if (header.Length < 12)
            return null;

        if (header.StartsWith("RIFF"u8))
            return Encoding.ASCII.GetString(header[8..12]) switch
            {
                "WEBP" => new MediaType("image/webp", ".webp"),
                "AVI " => new MediaType("video/x-msvideo", ".avi"),
                _ => null,
            };

        if (header[4..8].SequenceEqual("ftyp"u8))
            return DetectFromBrand(Encoding.ASCII.GetString(header[8..12]));

        if (header.StartsWith((ReadOnlySpan<byte>)[0x1A, 0x45, 0xDF, 0xA3]))
        {
            if (header.IndexOf("webm"u8) >= 0)
                return new MediaType("video/webm", ".webm");

            if (header.IndexOf("matroska"u8) >= 0)
                return new MediaType("video/x-matroska", ".mkv");
        }

        return null;
    }

    // Formats based on MP4 only differ by their brand. Audio has its own ones, which are left out.
    private static MediaType? DetectFromBrand(string brand) =>
        brand switch
        {
            "avif" or "avis" => new MediaType("image/avif", ".avif"),
            "heic" or "heix" or "heim" or "heis" or "hevc" or "hevx" => new MediaType(
                "image/heic",
                ".heic"
            ),
            "mif1" or "msf1" => new MediaType("image/heif", ".heif"),
            "qt  " => new MediaType("video/quicktime", ".mov"),
            "avc1" or "dash" or "f4v " or "mmp4" or "MSNV" or "XAVC" => new MediaType(
                "video/mp4",
                ".mp4"
            ),
            ['3', 'g', ..] => new MediaType("video/3gpp", ".3gp"),
            ['i', 's', 'o', ..] or ['m', 'p', '4', ..] or ['M', '4', 'V', ..] => new MediaType(
                "video/mp4",
                ".mp4"
            ),
            _ => null,
        };
}
