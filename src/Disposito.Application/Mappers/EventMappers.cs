using Disposito.Contract.Events;
using Disposito.Domain.Entities;

namespace Disposito.Application.Mappers;

public static class EventMappers
{
    extension(UpsertEventRequest src)
    {
        public Event ToEvent()
        {
            return new Event
            {
                Description = src.Description,
                EndDate = src.EndDate,
                IsPublished = src.IsPublished,
                Name = src.Name,
                PerPersonItemLimit = src.PerPersonItemLimit,
                StartDate = src.StartDate,
            };
        }
    }
}
