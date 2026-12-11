using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/registrations")]
public class RegistrationsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RegistrationDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var registrations = await dbContext.Registrations.AsNoTracking()
            .Select(registration => ToDto(registration))
            .ToListAsync(cancellationToken);
        return Ok(registrations);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RegistrationDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var registration = await dbContext.Registrations.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return registration is null ? NotFound() : Ok(registration);
    }

    [HttpPost]
    public async Task<ActionResult<RegistrationDto>> CreateAsync(RegistrationRequestDto request, CancellationToken cancellationToken)
    {
        var registration = new Registration(Guid.NewGuid(), request.EventId, request.ParticipantId,
            request.Status, request.CreatedAt);
        dbContext.Registrations.Add(registration);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(registration);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = registration.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, RegistrationRequestDto request, CancellationToken cancellationToken)
    {
        var registration = await dbContext.Registrations.FindAsync(new object[] { id }, cancellationToken);
        if (registration is null)
        {
            return NotFound();
        }

        dbContext.Entry(registration).CurrentValues.SetValues(
            new Registration(id, request.EventId, request.ParticipantId, request.Status, request.CreatedAt));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var registration = await dbContext.Registrations.FindAsync(new object[] { id }, cancellationToken);
        if (registration is null)
        {
            return NotFound();
        }

        dbContext.Registrations.Remove(registration);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static RegistrationDto ToDto(Registration registration) =>
        new(registration.Id, registration.EventId, registration.ParticipantId,
            registration.Status, registration.CreatedAt);
}
