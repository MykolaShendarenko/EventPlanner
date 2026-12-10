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

    [Fact]
    public void Title_Empty_ReturnsError()
    {
        var validator = new CreateEventValidator(new FixedTime());
        var dto = new CreateEventDto("", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), 30);

        var result = validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void EndDate_NotLaterThanStartDate_ReturnsError(int daysAfterStart)
    {
        var validator = new CreateEventValidator(new FixedTime());
        var startDate = Now.AddDays(1);
        var dto = new CreateEventDto("Семинар", "Описание", "Seminar",
            startDate, startDate.AddDays(daysAfterStart), 30);

        var result = validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.EndDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void MaxSeats_ZeroOrNegative_ReturnsError(int maxSeats)
    {
        var validator = new CreateEventValidator(new FixedTime());
        var dto = new CreateEventDto("Семинар", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), maxSeats);

        var result = validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.MaxSeats);
    }

    [Fact]
    public void ValidData_ReturnsNoErrors()
    {
        var validator = new CreateEventValidator(new FixedTime());
        var dto = new CreateEventDto("Семинар", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), 30);

        var result = validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }
}