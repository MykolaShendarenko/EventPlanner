using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SessionDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var sessions = await dbContext.Sessions.AsNoTracking()
            .Select(session => ToDto(session))
            .ToListAsync(cancellationToken);
        return Ok(sessions);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SessionDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var session = await dbContext.Sessions.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return session is null ? NotFound() : Ok(session);
    }

    [HttpPost]
    public async Task<ActionResult<SessionDto>> CreateAsync(SessionRequestDto request, CancellationToken cancellationToken)
    {
        var session = new Session(Guid.NewGuid(), request.EventId, request.SpeakerId,
            request.Title, request.StartDate, request.EndDate);
        dbContext.Sessions.Add(session);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(session);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = session.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, SessionRequestDto request, CancellationToken cancellationToken)
    {
        var session = await dbContext.Sessions.FindAsync(new object[] { id }, cancellationToken);
        if (session is null)
        {
            return NotFound();
        }

        dbContext.Entry(session).CurrentValues.SetValues(
            new Session(id, request.EventId, request.SpeakerId, request.Title, request.StartDate, request.EndDate));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var session = await dbContext.Sessions.FindAsync(new object[] { id }, cancellationToken);
        if (session is null)
        {
            return NotFound();
        }

        dbContext.Sessions.Remove(session);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static SessionDto ToDto(Session session) =>
        new(session.Id, session.EventId, session.SpeakerId, session.Title, session.StartDate, session.EndDate);
}
