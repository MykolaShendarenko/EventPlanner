namespace EventPlanner.Api.Dtos;

public record SessionRequestDto(
    Guid EventId,
    Guid SpeakerId,
    string Title,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate);

public record SessionDto(
    Guid Id,
    Guid EventId,
    Guid SpeakerId,
    string Title,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate);
