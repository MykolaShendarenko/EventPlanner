using EventPlanner.Core;
using FluentValidation;
using Moq;

namespace EventPlanner.Tests;

public class EventServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 10, 12, 0, 0, TimeSpan.Zero);

    private sealed class FixedTime : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public async Task CreateAsync_ValidEvent_SavesToRepositoryOnce()
    {
        var repository = new Mock<IEventRepository>();
        repository.Setup(x => x.AddAsync(It.IsAny<Event>()))
            .Returns(Task.CompletedTask);
        var service = new EventService(repository.Object, new CreateEventValidator(new FixedTime()));
        var createEvent = new CreateEventDto("Семинар", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), 30);

        var exception = await Record.ExceptionAsync(() => service.CreateAsync(createEvent));

        repository.Verify(x => x.AddAsync(It.Is<Event>(e =>
            e.Title == createEvent.Title &&
            e.Description == createEvent.Description &&
            e.Category == createEvent.Category &&
            e.StartDate == createEvent.StartDate &&
            e.EndDate == createEvent.EndDate &&
            e.MaxSeats == createEvent.MaxSeats)), Times.Once);
        Assert.Null(exception);
    }

    [Fact]
    public async Task CreateAsync_InvalidEvent_DoesNotSaveToRepository()
    {
        var repository = new Mock<IEventRepository>();
        var service = new EventService(repository.Object, new CreateEventValidator(new FixedTime()));
        var createEvent = new CreateEventDto("", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), 30);

        var exception = await Record.ExceptionAsync(() => service.CreateAsync(createEvent));

        repository.Verify(x => x.AddAsync(It.IsAny<Event>()), Times.Never);
        Assert.IsType<ValidationException>(exception);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEvents()
    {
        var repository = new Mock<IEventRepository>();
        var @event = new Event(Guid.NewGuid(), "Семинар", "Описание", "Seminar",
            Now.AddDays(1), Now.AddDays(2), 30);
        repository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new[] { @event });
        var service = new EventService(repository.Object, new CreateEventValidator(new FixedTime()));

        var result = await service.GetAllAsync();

        Assert.Equal(new EventResponseDto(@event.Id, @event.Title, @event.Description,
            @event.Category, @event.StartDate, @event.EndDate, @event.MaxSeats), Assert.Single(result));
    }
}
