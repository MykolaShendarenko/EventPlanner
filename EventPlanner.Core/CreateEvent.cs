using FluentValidation;

namespace EventPlanner.Core;

public record CreateEventDto(string Title, string Description, string Category,
    DateTimeOffset StartDate, DateTimeOffset EndDate, int MaxSeats);

public class CreateEventValidator : AbstractValidator<CreateEventDto>
{
    public CreateEventValidator(TimeProvider time)
    {
    }
}