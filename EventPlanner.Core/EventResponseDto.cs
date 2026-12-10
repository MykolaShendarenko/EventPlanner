namespace EventPlanner.Core;

public record EventResponseDto(
    Guid Id,
    string Title,
    string Description,
    string Category,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    int MaxSeats);
