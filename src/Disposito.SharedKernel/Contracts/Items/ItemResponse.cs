namespace Disposito.SharedKernel.Contracts.Items;

public record ItemResponse(
    string ContentType,
    int EventId,
    string FileName,
    bool IsApproved,
    int ItemId,
    long Size,
    DateTime UploadedAtUtc,
    int UploadedBy
);
