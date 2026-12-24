namespace Disposito.Application.Media;

/// <summary>
/// File sent by a user, whose content has to be seekable
/// </summary>
public record MediaFile(Stream Content, string Name, long Size);
