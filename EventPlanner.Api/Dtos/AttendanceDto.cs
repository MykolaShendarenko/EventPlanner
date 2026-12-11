namespace EventPlanner.Api.Dtos;

public record AttendanceRequestDto(
    Guid RegistrationId,
    bool IsPresent,
    DateTimeOffset MarkedAt);

public record AttendanceDto(
    Guid Id,
    Guid RegistrationId,
    bool IsPresent,
    DateTimeOffset MarkedAt);
