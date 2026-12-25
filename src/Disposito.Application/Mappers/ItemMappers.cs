using Disposito.Contract.Items;
using Disposito.Domain.Entities;

namespace Disposito.Application.Mappers;

public static class ItemMappers
{
    extension(Item src)
    {
        public ItemResponse ToItemResponse()
        {
            return new ItemResponse(
                ContentType: src.ContentType,
                EventId: src.EventId,
                FileName: src.FileName,
                IsApproved: src.IsApproved,
                ItemId: src.Id,
                Size: src.Size,
                UploadedAtUtc: src.UploadedAtUtc,
                UploadedBy: src.CreatedBy
            );
        }
    }
}
