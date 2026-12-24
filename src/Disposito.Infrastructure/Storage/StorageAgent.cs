using Disposito.Domain.Architecture.Storage;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Microsoft.Extensions.Options;

namespace Disposito.Infrastructure.Storage;

public class StorageAgent(IOptions<StorageOptions> storageOptions) : IStorageAgent
{
    private readonly string _rootPath = storageOptions.Value.RootPath;

    public void Delete(string reference) => File.Delete(Path.Combine(_rootPath, reference));

    public Stream? Open(string reference)
    {
        try
        {
            // Lets the file be deleted while it is being read, which Windows refuses by default.
            return new FileStream(
                Path.Combine(_rootPath, reference),
                new FileStreamOptions
                {
                    Options = FileOptions.Asynchronous,
                    Share = FileShare.Read | FileShare.Delete,
                }
            );
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    public async Task<string> Save(Stream content, string extension, CancellationToken ct)
    {
        Directory.CreateDirectory(_rootPath);

        var reference = $"{Guid.CreateVersion7():N}{extension}";
        var path = Path.Combine(_rootPath, reference);

        try
        {
            await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            await content.CopyToAsync(file, ct);
        }
        catch
        {
            File.Delete(path);
            throw;
        }

        return reference;
    }
}
