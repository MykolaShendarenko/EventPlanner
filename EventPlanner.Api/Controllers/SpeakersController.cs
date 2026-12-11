using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/speakers")]
public class SpeakersController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SpeakerDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var speakers = await dbContext.Speakers.AsNoTracking()
            .Select(speaker => ToDto(speaker))
            .ToListAsync(cancellationToken);
        return Ok(speakers);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpeakerDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var speaker = await dbContext.Speakers.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return speaker is null ? NotFound() : Ok(speaker);
    }

    [HttpPost]
    public async Task<ActionResult<SpeakerDto>> CreateAsync(SpeakerRequestDto request, CancellationToken cancellationToken)
    {
        var speaker = new Speaker(Guid.NewGuid(), request.FullName, request.Email, request.Bio);
        dbContext.Speakers.Add(speaker);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(speaker);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = speaker.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, SpeakerRequestDto request, CancellationToken cancellationToken)
    {
        var speaker = await dbContext.Speakers.FindAsync(new object[] { id }, cancellationToken);
        if (speaker is null)
        {
            return NotFound();
        }

        dbContext.Entry(speaker).CurrentValues.SetValues(
            new Speaker(id, request.FullName, request.Email, request.Bio));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var speaker = await dbContext.Speakers.FindAsync(new object[] { id }, cancellationToken);
        if (speaker is null)
        {
            return NotFound();
        }

        dbContext.Speakers.Remove(speaker);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static SpeakerDto ToDto(Speaker speaker) =>
        new(speaker.Id, speaker.FullName, speaker.Email, speaker.Bio);
}
