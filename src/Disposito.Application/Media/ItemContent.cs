namespace Disposito.Application.Media;

/// <summary>
/// File of an item, whose content has to be disposed of by whoever reads it
/// </summary>
public record ItemContent(Stream Content, string ContentType, string FileName);
