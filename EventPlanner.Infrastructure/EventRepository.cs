using EventPlanner.Core;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure;

public class EventRepository(AppDbContext dbContext) : IEventRepository
{
    public async Task AddAsync(Event eventToAdd)
    {
        await dbContext.Events.AddAsync(eventToAdd);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Event>> GetAllAsync()
    {
        return await dbContext.Events.AsNoTracking().ToListAsync();
    }
}
