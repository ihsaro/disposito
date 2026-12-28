using Disposito.Domain.Entities;
using Disposito.SharedKernel.Contracts.Events;

namespace Disposito.Application.Mappers;

public static class EventMappers
{
    extension(Event src)
    {
        public EventResponse ToEventResponse()
        {
            return new EventResponse(
                Description: src.Description,
                EndDate: src.EndDate,
                EventId: src.Id,
                IsPublished: src.IsPublished,
                Name: src.Name,
                PerPersonItemLimit: src.PerPersonItemLimit,
                PerPersonMegabyteLimit: src.PerPersonMegabyteLimit,
                StartDate: src.StartDate
            );
        }
    }

    extension(UpsertEventRequest src)
    {
        public void ApplyTo(Event dest)
        {
            dest.Description = src.Description;
            dest.EndDate = src.EndDate;
            dest.IsPublished = src.IsPublished;
            dest.Name = src.Name;
            dest.PerPersonItemLimit = src.PerPersonItemLimit;
            dest.PerPersonMegabyteLimit = src.PerPersonMegabyteLimit;
            dest.StartDate = src.StartDate;
        }

        public Event ToEvent()
        {
            return new Event
            {
                Description = src.Description,
                EndDate = src.EndDate,
                IsPublished = src.IsPublished,
                Name = src.Name,
                PerPersonItemLimit = src.PerPersonItemLimit,
                PerPersonMegabyteLimit = src.PerPersonMegabyteLimit,
                StartDate = src.StartDate,
            };
        }
    }
}
