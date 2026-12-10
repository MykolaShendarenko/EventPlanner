using EventPlanner.Core;
using FluentValidation.TestHelper;
using Xunit;

namespace EventPlanner.Tests;

public class CreateEventValidatorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    private sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public void StartDate_InPast_ReturnsError()
    {
        var validator = new CreateEventValidator(new FixedTime());
        var dto = new CreateEventDto("Семинар", "Описание", "Seminar",
            Now.AddDays(-1), Now.AddDays(1), 30);

        var result = validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.StartDate);
    }
}