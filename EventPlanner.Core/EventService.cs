using FluentValidation;

namespace EventPlanner.Core;

public class EventService(
    IEventRepository repository,
    IValidator<CreateEventDto> validator)
{
    public async Task<EventResponseDto> CreateAsync(CreateEventDto createEvent)
    {
        await validator.ValidateAndThrowAsync(createEvent);

        var eventToCreate = new Event(
            Guid.NewGuid(),
            createEvent.Title,
            createEvent.Description,
            createEvent.Category,
            createEvent.StartDate,
            createEvent.EndDate,
            createEvent.MaxSeats);

        await repository.AddAsync(eventToCreate);

        return new EventResponseDto(
            eventToCreate.Id,
            eventToCreate.Title,
            eventToCreate.Description,
            eventToCreate.Category,
            eventToCreate.StartDate,
            eventToCreate.EndDate,
            eventToCreate.MaxSeats);
    }

    public async Task<IReadOnlyList<EventResponseDto>> GetAllAsync()
    {
        var events = await repository.GetAllAsync();

        return events.Select(eventItem => new EventResponseDto(
            eventItem.Id,
            eventItem.Title,
            eventItem.Description,
            eventItem.Category,
            eventItem.StartDate,
            eventItem.EndDate,
            eventItem.MaxSeats)).ToList();
    }
}
