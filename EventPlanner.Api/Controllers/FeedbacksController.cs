using EventPlanner.Api.Dtos;
using EventPlanner.Core;
using EventPlanner.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/feedbacks")]
public class FeedbacksController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FeedbackDto>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var feedbackItems = await dbContext.Feedbacks.AsNoTracking()
            .Select(feedback => ToDto(feedback))
            .ToListAsync(cancellationToken);
        return Ok(feedbackItems);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FeedbackDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var feedback = await dbContext.Feedbacks.AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => ToDto(item))
            .SingleOrDefaultAsync(cancellationToken);
        return feedback is null ? NotFound() : Ok(feedback);
    }

    [HttpPost]
    public async Task<ActionResult<FeedbackDto>> CreateAsync(FeedbackRequestDto request, CancellationToken cancellationToken)
    {
        var feedback = new Feedback(Guid.NewGuid(), request.RegistrationId, request.Rating, request.Comment);
        dbContext.Feedbacks.Add(feedback);
        await dbContext.SaveChangesAsync(cancellationToken);
        var response = ToDto(feedback);
        return CreatedAtAction(nameof(GetByIdAsync), new { id = feedback.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, FeedbackRequestDto request, CancellationToken cancellationToken)
    {
        var feedback = await dbContext.Feedbacks.FindAsync(new object[] { id }, cancellationToken);
        if (feedback is null)
        {
            return NotFound();
        }

        dbContext.Entry(feedback).CurrentValues.SetValues(
            new Feedback(id, request.RegistrationId, request.Rating, request.Comment));
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var feedback = await dbContext.Feedbacks.FindAsync(new object[] { id }, cancellationToken);
        if (feedback is null)
        {
            return NotFound();
        }

        dbContext.Feedbacks.Remove(feedback);
        await dbContext.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static FeedbackDto ToDto(Feedback feedback) =>
        new(feedback.Id, feedback.RegistrationId, feedback.Rating, feedback.Comment);
}
