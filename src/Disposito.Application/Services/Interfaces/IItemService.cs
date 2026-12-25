using Disposito.Application.Media;
using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IItemService
{
    Task<Result<ItemResponse>> ApproveItem(int itemId, CancellationToken ct);
    Task<Result> DeleteItem(int itemId, CancellationToken ct);
    Task<Result<ItemContent>> GetItemContent(int itemId, CancellationToken ct);
    Task<Result<IEnumerable<ItemResponse>>> ListItems(int eventId, CancellationToken ct);
    Task<Result<ItemResponse>> RevokeItemApproval(int itemId, CancellationToken ct);
    Task<Result<IEnumerable<ItemResponse>>> UploadItems(
        int eventId,
        IReadOnlyList<MediaFile> files,
        CancellationToken ct
    );
}
