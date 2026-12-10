using EventPlanner.Core;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(EventService eventService) : ControllerBase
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
}
