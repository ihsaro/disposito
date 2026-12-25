using System.IO.Compression;

namespace Disposito.Application.Media;

/// <summary>
/// Files of several items to be downloaded as a single zip file, which is only put together while
/// being sent, so that it never has to fit in memory or on the disk
/// </summary>
/// <param name="FileName">Name of the zip file</param>
/// <param name="Items">Files to put in it, each one only being opened when its turn comes</param>
public record ItemArchive(string FileName, IEnumerable<ItemContent> Items)
{
    private const string ForbiddenCharacters = "/\\<>:\"|?*";

    public async Task WriteTo(Stream destination, CancellationToken ct)
    {
        // Windows sees no difference between lower and upper case.
        HashSet<string> names = new(StringComparer.OrdinalIgnoreCase);

        await using var archive = await ZipArchive.CreateAsync(
            destination,
            ZipArchiveMode.Create,
            leaveOpen: true,
            entryNameEncoding: null,
            ct
        );

        foreach (var item in Items)
        {
            await using var content = item.Content;

            // Pictures and videos hardly get any smaller. They are compressed regardless, as some
            // apps can't read a file that is not when the zip was put together while being sent.
            var entry = archive.CreateEntry(
                GetEntryName(item.FileName, names),
                CompressionLevel.Fastest
            );

            await using var entryContent = await entry.OpenAsync(ct);
            await content.CopyToAsync(entryContent, ct);
        }
    }

    // The name comes from the user who uploaded the file. It must neither lead out of the folder
    // the zip is extracted to, nor be one that Windows refuses.
    private static string GetEntryName(string fileName, HashSet<string> names)
    {
        var safeName = string.Concat(
            fileName.Select(x => char.IsControl(x) || ForbiddenCharacters.Contains(x) ? '_' : x)
        );
        var name = safeName;

        // Phones often give their pictures the same name.
        for (var copy = 2; !names.Add(name); copy++)
            name =
                $"{Path.GetFileNameWithoutExtension(safeName)} ({copy}){Path.GetExtension(safeName)}";

        return name;
    }
}
