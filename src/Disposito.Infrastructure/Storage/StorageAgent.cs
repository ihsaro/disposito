using Disposito.Domain.Architecture.Storage;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Microsoft.Extensions.Options;

namespace Disposito.Infrastructure.Storage;

public class StorageAgent(IOptions<StorageOptions> storageOptions) : IStorageAgent
{
    private readonly string _rootPath = storageOptions.Value.RootPath;

    public void Delete(string reference) => File.Delete(Path.Combine(_rootPath, reference));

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
