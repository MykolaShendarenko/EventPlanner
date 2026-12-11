using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/attendances")]
public class AttendancesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AttendanceDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var attendances = await dbContext.Attendances.AsNoTracking()
            .Select(attendance => ToDto(attendance))
            .ToListAsync(cancellationToken);
        return Ok(attendances);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AttendanceDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var attendance = await dbContext.Attendances.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return attendance is null ? NotFound() : Ok(attendance);
    }

    [HttpPost]
    public async Task<ActionResult<AttendanceDto>> CreateAsync(AttendanceRequestDto request, CancellationToken cancellationToken)
    {
        var attendance = new Attendance(Guid.NewGuid(), request.RegistrationId, request.IsPresent, request.MarkedAt);
        dbContext.Attendances.Add(attendance);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(attendance);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = attendance.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, AttendanceRequestDto request, CancellationToken cancellationToken)
    {
        var attendance = await dbContext.Attendances.FindAsync(new object[] { id }, cancellationToken);
        if (attendance is null)
        {
            return NotFound();
        }

        dbContext.Entry(attendance).CurrentValues.SetValues(
            new Attendance(id, request.RegistrationId, request.IsPresent, request.MarkedAt));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var attendance = await dbContext.Attendances.FindAsync(new object[] { id }, cancellationToken);
        if (attendance is null)
        {
            return NotFound();
        }

        dbContext.Attendances.Remove(attendance);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static AttendanceDto ToDto(Attendance attendance) =>
        new(attendance.Id, attendance.RegistrationId, attendance.IsPresent, attendance.MarkedAt);
}
