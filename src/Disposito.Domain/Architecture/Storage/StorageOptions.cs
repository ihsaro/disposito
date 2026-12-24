namespace Disposito.Domain.Architecture.Storage;

public class StorageOptions
{
    public const string Section = "Storage";

    /// <summary>
    /// Directory the files are saved in
    /// </summary>
    public string RootPath { get; set; } = string.Empty;
}
