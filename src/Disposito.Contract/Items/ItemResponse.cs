namespace Disposito.Contract.Items;

public record ItemResponse(
    string ContentType,
    int EventId,
    string FileName,
    int ItemId,
    long Size,
    DateTime UploadedAtUtc,
    int UploadedBy
);
