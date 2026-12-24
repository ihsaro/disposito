namespace Disposito.Domain.Architecture.Storage.Interfaces;

public interface IStorageAgent
{
    /// <summary>
    /// Deletes a file, doing nothing if it is already gone
    /// </summary>
    /// <param name="reference">Reference returned when the file was saved</param>
    void Delete(string reference);

    /// <summary>
    /// Opens a file for reading
    /// </summary>
    /// <param name="reference">Reference returned when the file was saved</param>
    /// <returns>Content of the file, to be disposed of by the caller, or null if the file is gone</returns>
    Stream? Open(string reference);

    /// <summary>
    /// Saves a file under a generated name, leaving nothing behind if it cannot be saved entirely
    /// </summary>
    /// <param name="content">Content of the file</param>
    /// <param name="extension">Extension of the file, starting with a dot</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Reference of the file, to be used for finding it again</returns>
    Task<string> Save(Stream content, string extension, CancellationToken ct);
}
