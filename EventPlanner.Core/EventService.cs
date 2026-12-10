using FluentValidation;

namespace EventPlanner.Core;

public class EventService(
    IEventRepository repository,
    IValidator<CreateEventDto> validator)
{
    public Task<EventResponseDto> CreateAsync(CreateEventDto createEvent)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<EventResponseDto>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
}
