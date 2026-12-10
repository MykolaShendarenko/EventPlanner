using FluentValidation;

namespace EventPlanner.Core;

public class CreateEventValidator : AbstractValidator<CreateEventDto>
{
    public CreateEventValidator(TimeProvider time)
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Название события обязательно.");

        RuleFor(x => x.StartDate)
            .Must(d => d > time.GetUtcNow())
            .WithMessage("Дата начала должна быть позже текущего времени.");

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("Дата окончания должна быть позже даты начала.");

        RuleFor(x => x.MaxSeats)
            .GreaterThan(0)
            .WithMessage("Лимит мест должен быть больше нуля.");
    }
}
