namespace EventPlanner.Core;

public interface IEventRepository
{
    Task AddAsync(Event eventToAdd);

    Task<IReadOnlyList<Event>> GetAllAsync();
}
