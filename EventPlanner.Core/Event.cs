namespace EventPlanner.Core;

public record Event(
    Guid Id,
    string Title,
    string Description,
    string Category,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int MaxSeats);
