using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Result;

namespace Disposito.Application.Services.Interfaces;

public interface IItemService
{
    Task<Result> DeleteItem(string itemId, CancellationToken ct);
    Task<Result<ItemResponse>> ListItems(CancellationToken ct);
    Task<Result> UploadItems(CancellationToken ct);
}
