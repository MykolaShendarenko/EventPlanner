namespace EventPlanner.Core;

public record Session(
    Guid Id,
    Guid EventId,
    Guid SpeakerId,
    string Title,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate);
