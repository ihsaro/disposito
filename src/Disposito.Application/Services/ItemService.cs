using Disposito.Application.Mappers;
using Disposito.Application.Media;
using Disposito.Application.Services.Interfaces;
using Disposito.Domain.Architecture.Persistence.Interfaces;
using Disposito.Domain.Architecture.Result;
using Disposito.Domain.Architecture.Session.Interfaces;
using Disposito.Domain.Architecture.Specification;
using Disposito.Domain.Architecture.Storage.Interfaces;
using Disposito.Domain.Constants;
using Disposito.Domain.Entities;
using Disposito.Domain.Repositories;
using Disposito.SharedKernel.Constants;
using Disposito.SharedKernel.Contracts.Items;

namespace Disposito.Application.Services;

public class ItemService(
    IApplicationDbContext db,
    IRepository<Event> eventRepository,
    IRepository<Item> itemRepository,
    ISessionAgent session,
    IStorageAgent storage
) : IItemService
{
    private const long BytesPerMegabyte = 1_000_000;

    public Task<Result<IEnumerable<ItemResponse>>> ApproveItems(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    ) => SetApprovals(itemIds, true, ct);

    public async Task<Result<IEnumerable<int>>> DeleteItems(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    )
    {
        var isAdmin = IsAdmin();
        var userId = session.UserId;

        var result = await itemRepository.ListAsync(
            new Specification<Item>
            {
                Criteria = x => itemIds.Contains(x.Id) && (isAdmin || x.CreatedBy == userId),
            },
            ct
        );
        var items = result.ToList();

        if (items.Count == 0)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        // The files go first, so that a failure leaves the references behind and the deletion can be
        // tried again. For the same reason, it can no longer be cancelled from here.
        foreach (var item in items)
            storage.Delete(item.FileReference);

        itemRepository.Delete(items);
        await db.CommitAsync(CancellationToken.None);

        return items.Select(x => x.Id).Order().ToList();
    }

    public async Task<Result<ItemArchive>> GetItemArchive(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    )
    {
        var items = await GetVisibleItems(itemIds, ct);

        if (items.Count == 0)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        // Named after the event, unless the items come from several ones.
        var name = items.Select(x => x.Event.Name).Distinct().ToList() is [var eventName]
            ? eventName
            : "Disposito";

        return new ItemArchive($"{name}.zip", items.Select(OpenItem).OfType<ItemContent>());
    }

    public async Task<Result<ItemContent>> GetItemContent(int itemId, CancellationToken ct)
    {
        var items = await GetVisibleItems([itemId], ct);

        if (items.Select(OpenItem).SingleOrDefault() is not { } content)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        return content;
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

    public Task<Result<IEnumerable<ItemResponse>>> RevokeItemApprovals(
        IReadOnlyList<int> itemIds,
        CancellationToken ct
    ) => SetApprovals(itemIds, false, ct);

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

        if (await CheckUploadLimit(@event, files, ct) is Error error)
            return error;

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

    // An event is limited by number, by size, or not at all. Someone may already have more than that, if
    // the limit was changed since: what they have stays, and they only can't add to it.
    private async Task<Result> CheckUploadLimit(
        Event @event,
        IReadOnlyList<MediaFile> files,
        CancellationToken ct
    )
    {
        var userId = session.UserId;

        var uploadedItems = new Specification<Item>
        {
            Criteria = x => x.EventId == @event.Id && x.CreatedBy == userId,
        };

        if (
            @event.PerPersonItemLimit is { } maxItems
            && await itemRepository.CountAsync(uploadedItems, ct) + files.Count > maxItems
        )
            return new Error(Errors.ItemLimitExceeded, ErrorType.BadRequest);

        if (
            @event.PerPersonMegabyteLimit is { } maxMegabytes
            && await itemRepository.SumAsync(uploadedItems, x => x.Size, ct)
                + files.Sum(x => x.Size)
                > maxMegabytes * BytesPerMegabyte
        )
            return new Error(Errors.SizeLimitExceeded, ErrorType.BadRequest);

        return new Ok();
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

    // Same items as the ones listed, hence users not seeing any while the event is unpublished.
    private async Task<List<Item>> GetVisibleItems(IReadOnlyList<int> itemIds, CancellationToken ct)
    {
        var isAdmin = IsAdmin();
        var userId = session.UserId;

        var items = await itemRepository.ListAsync(
            new Specification<Item>
            {
                Criteria = x =>
                    itemIds.Contains(x.Id)
                    && (
                        isAdmin || (x.Event.IsPublished && (x.IsApproved || x.CreatedBy == userId))
                    ),
                Includes = [x => x.Event],
            },
            ct
        );

        return items.OrderBy(x => x.Id).ToList();
    }

    private bool IsAdmin() => session.IsInRole(Roles.Admin);

    private ItemContent? OpenItem(Item item)
    {
        // The file is already gone if deleting the item failed halfway.
        if (storage.Open(item.FileReference) is not { } content)
            return null;

        // The name comes from the user who uploaded the file, so it is given the extension of what
        // the file really is. Otherwise, a picture could be downloaded as a web page or a script.
        var fileName = Path.ChangeExtension(item.FileName, Path.GetExtension(item.FileReference));

        return new ItemContent(content, item.ContentType, fileName);
    }

    private async Task<Result<IEnumerable<ItemResponse>>> SetApprovals(
        IReadOnlyList<int> itemIds,
        bool isApproved,
        CancellationToken ct
    )
    {
        var result = await itemRepository.ListAsync(
            new Specification<Item> { Criteria = x => itemIds.Contains(x.Id) },
            ct
        );
        var items = result.OrderBy(x => x.Id).ToList();

        if (items.Count == 0)
            return new Error(Errors.ItemNotFound, ErrorType.NotFound);

        foreach (var item in items)
            item.IsApproved = isApproved;

        itemRepository.Update(items);
        await db.CommitAsync(ct);

        return items.Select(x => x.ToItemResponse()).ToList();
    }
}
