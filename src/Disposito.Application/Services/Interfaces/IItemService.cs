using Disposito.Application.Media;
using Disposito.Domain.Architecture.Result;
using Disposito.SharedKernel.Contracts.Items;

namespace Disposito.Application.Services.Interfaces;

public interface IItemService
{
    /// <summary>
    /// Approves several items, leaving out the ones that do not exist anymore
    /// </summary>
    /// <returns>Items that were approved, or an error if none of them exists</returns>
    Task<Result<IEnumerable<ItemResponse>>> ApproveItems(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    );

    /// <summary>
    /// Deletes several items, leaving out the ones that do not exist anymore or that the user is not
    /// allowed to delete
    /// </summary>
    /// <returns>Ids of the items that were deleted, or an error if none of them could be</returns>
    Task<Result<IEnumerable<int>>> DeleteItems(IReadOnlyList<int> itemIds, CancellationToken ct);

    /// <summary>
    /// Puts the files of several items in a zip file, leaving out the ones that do not exist anymore
    /// or that the user is not allowed to see
    /// </summary>
    /// <returns>Zip file to be written, or an error if there is nothing to put in it</returns>
    Task<Result<ItemArchive>> GetItemArchive(IReadOnlyList<int> itemIds, CancellationToken ct);

    Task<Result<ItemContent>> GetItemContent(int itemId, CancellationToken ct);
    Task<Result<IEnumerable<ItemResponse>>> ListItems(int eventId, CancellationToken ct);

    /// <summary>
    /// Stops sharing several items, leaving out the ones that do not exist anymore
    /// </summary>
    /// <returns>Items that are no longer approved, or an error if none of them exists</returns>
    Task<Result<IEnumerable<ItemResponse>>> RevokeItemApprovals(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    );

    Task<Result<IEnumerable<ItemResponse>>> UploadItems(
        int eventId,
        IReadOnlyList<MediaFile> files,
        CancellationToken ct
    );
}
