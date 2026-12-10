namespace EventPlanner.Core;

public record CreateEventDto(string Title, string Description, string Category,
    DateTimeOffset StartDate, DateTimeOffset EndDate, int MaxSeats);
