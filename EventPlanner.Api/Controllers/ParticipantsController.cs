using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/participants")]
public class ParticipantsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ParticipantDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var participants = await dbContext.Participants.AsNoTracking()
            .Select(participant => ToDto(participant))
            .ToListAsync(cancellationToken);
        return Ok(participants);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ParticipantDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var participant = await dbContext.Participants.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return participant is null ? NotFound() : Ok(participant);
    }

    [HttpPost]
    public async Task<ActionResult<ParticipantDto>> CreateAsync(ParticipantRequestDto request, CancellationToken cancellationToken)
    {
        var participant = new Participant(Guid.NewGuid(), request.FullName, request.Email);
        dbContext.Participants.Add(participant);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(participant);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = participant.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, ParticipantRequestDto request, CancellationToken cancellationToken)
    {
        var participant = await dbContext.Participants.FindAsync(new object[] { id }, cancellationToken);
        if (participant is null)
        {
            return NotFound();
        }

        dbContext.Entry(participant).CurrentValues.SetValues(
            new Participant(id, request.FullName, request.Email));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var participant = await dbContext.Participants.FindAsync(new object[] { id }, cancellationToken);
        if (participant is null)
        {
            return NotFound();
        }

        dbContext.Participants.Remove(participant);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static ParticipantDto ToDto(Participant participant) =>
        new(participant.Id, participant.FullName, participant.Email);
}
