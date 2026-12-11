using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(EventService eventService, AppDbContext dbContext) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventResponseDto>> CreateAsync(CreateEventDto createEvent)
    {
        try
        {
            var createdEvent = await eventService.CreateAsync(createEvent);
            return StatusCode(StatusCodes.Status201Created, createdEvent);
        }
        catch (ValidationException exception)
        {
            var errors = exception.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());

            return BadRequest(new ValidationProblemDetails(errors));
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EventResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EventResponseDto>>> GetAllAsync()
    {
        return Ok(await eventService.GetAllAsync());
    }

    [HttpGet("{id:guid}/statistics")]
    [ProducesResponseType(typeof(EventStatisticsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventStatisticsDto>> GetStatisticsAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await dbContext.Events.AnyAsync(eventItem => eventItem.Id == id, cancellationToken))
        {
            return NotFound();
        }

        var registrations = dbContext.Registrations.Where(registration => registration.EventId == id);
        var registrationCount = await registrations.CountAsync(cancellationToken);
        var attendeeCount = await dbContext.Attendances
            .Where(attendance => attendance.IsPresent &&
                registrations.Any(registration => registration.Id == attendance.RegistrationId))
            .CountAsync(cancellationToken);
        var averageRating = await dbContext.Feedbacks
            .Where(feedback => registrations.Any(registration => registration.Id == feedback.RegistrationId))
            .Select(feedback => (double?)feedback.Rating)
            .AverageAsync(cancellationToken);

        return Ok(new EventStatisticsDto(registrationCount, attendeeCount, averageRating));
    }
}
