using Disposito.Application.Mappers;
using Disposito.Application.Media;
using Disposito.Application.Services.Interfaces;
using Disposito.Contract.Constants;
using Disposito.Contract.Items;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Architecture.Specification;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Disposito.Domain.Constants;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;

namespace Disposito.Application.Services;

public class ItemService(
    IApplicationDbContext db,
    IRepository<Event> eventRepository,
    IRepository<Item> itemRepository,
    ISessionAgent session,
    IStorageAgent storage
) : IItemService
{
    public Task<Result<ItemResponse>> ApproveItem(int itemId, CancellationToken ct) =>
        SetApproval(itemId, true, ct);

    public async Task<Result> DeleteItem(int itemId, CancellationToken ct)
    {
        var isAdmin = IsAdmin();
        var userId = session.UserId;

        var item = await itemRepository.GetAsync(
            new Specification<Item>
            {
                Criteria = x => x.Id == itemId && (isAdmin || x.CreatedBy == userId),
            },
            ct
        );

        if (item is null)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        // The file goes first, so that a failure leaves the reference behind and the deletion can be
        // tried again. For the same reason, it can no longer be cancelled from here.
        storage.Delete(item.FileReference);

        itemRepository.Delete(item);
        await db.CommitAsync(CancellationToken.None);

        return new Ok();
    }

    public async Task<Result<ItemContent>> GetItemContent(int itemId, CancellationToken ct)
    {
        var isAdmin = IsAdmin();
        var userId = session.UserId;

        // Same items as the ones listed, hence users not seeing any while the event is unpublished.
        var item = await itemRepository.GetAsync(
            new Specification<Item>
            {
                Criteria = x =>
                    x.Id == itemId
                    && (
                        isAdmin || (x.Event.IsPublished && (x.IsApproved || x.CreatedBy == userId))
                    ),
            },
            ct
        );

        // The file is already gone if deleting the item failed halfway.
        if (item is null || storage.Open(item.FileReference) is not { } content)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        // The name comes from the user who uploaded the file, so it is given the extension of what
        // the file really is. Otherwise, a picture could be downloaded as a web page or a script.
        var fileName = Path.ChangeExtension(item.FileName, Path.GetExtension(item.FileReference));

        return new ItemContent(content, item.ContentType, fileName);
    }

    public async Task<Result<IEnumerable<ItemResponse>>> ListItems(
        int eventId,
        CancellationToken ct
    )
    {
        if (await GetVisibleEvent(eventId, ct) is null)
            return new Error(Errors.EventNotFound, ErrorType.NotFound);

        var isAdmin = IsAdmin();
        var userId = session.UserId;

        // Users see the items approved by an admin, and their own ones even before that.
        var items = await itemRepository.ListAsync(
            new Specification<Item>
            {
                Criteria = x =>
                    x.EventId == eventId && (isAdmin || x.IsApproved || x.CreatedBy == userId),
            },
            ct
        );

        return items.OrderBy(x => x.Id).Select(x => x.ToItemResponse()).ToList();
    }

    public Task<Result<ItemResponse>> RevokeItemApproval(int itemId, CancellationToken ct) =>
        SetApproval(itemId, false, ct);

    public async Task<Result<IEnumerable<ItemResponse>>> UploadItems(
        int eventId,
        IReadOnlyList<MediaFile> files,
        CancellationToken ct
    )
    {
        var @event = await GetVisibleEvent(eventId, ct);

        if (@event is null)
            return new Error(Errors.EventNotFound, ErrorType.NotFound);

        if (files.Count == 0)
            return new Error(Errors.NoItemUploaded, ErrorType.BadRequest);

        if (await ExceedsItemLimit(@event, files.Count, ct))
            return new Error(Errors.ItemLimitExceeded, ErrorType.BadRequest);

        // Every file is checked before any is saved, as either all or none are uploaded.
        List<MediaType> types = [];

        foreach (var file in files)
        {
            if (await MediaType.Detect(file.Content, ct) is not { } type)
                return new Error(Errors.InvalidItemType, ErrorType.BadRequest);

            types.Add(type);
        }

        List<Item> items = [];

        try
        {
            foreach (var (file, type) in files.Zip(types))
            {
                items.Add(
                    new Item
                    {
                        ContentType = type.ContentType,
                        EventId = eventId,
                        FileName = file.Name,
                        FileReference = await storage.Save(file.Content, type.Extension, ct),
                        IsApproved = false,
                        Size = file.Size,
                        UploadedAtUtc = DateTime.UtcNow,
                    }
                );
            }

            itemRepository.Create(items);
            await db.CommitAsync(ct);
        }
        catch
        {
            // Without their references, the files saved so far could never be found again.
            foreach (var item in items)
                storage.Delete(item.FileReference);

            throw;
        }

        return items.Select(x => x.ToItemResponse()).ToList();
    }

    private async Task<bool> ExceedsItemLimit(Event @event, int newItems, CancellationToken ct)
    {
        if (@event.PerPersonItemLimit is not { } limit)
            return false;

        var userId = session.UserId;

        var uploadedItems = await itemRepository.CountAsync(
            new Specification<Item>
            {
                Criteria = x => x.EventId == @event.Id && x.CreatedBy == userId,
            },
            ct
        );

        return uploadedItems + newItems > limit;
    }

    // Only admins see events that are not published yet.
    private Task<Event?> GetVisibleEvent(int eventId, CancellationToken ct)
    {
        var isAdmin = IsAdmin();

        return eventRepository.GetAsync(
            new Specification<Event>
            {
                Criteria = x => x.Id == eventId && (isAdmin || x.IsPublished),
            },
            ct
        );
    }

    private bool IsAdmin() => session.IsInRole(Roles.Admin);

    private async Task<Result<ItemResponse>> SetApproval(
        int itemId,
        bool isApproved,
        CancellationToken ct
    )
    {
        var item = await itemRepository.GetByIdAsync(itemId, ct);

        if (item is null)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        item.IsApproved = isApproved;

        itemRepository.Update(item);
        await db.CommitAsync(ct);

        return item.ToItemResponse();
    }
}
