namespace EventPlanner.Core;

public record Attendance(
    Guid Id,
    Guid RegistrationId,
    bool IsPresent,
    DateTimeOffset MarkedAt);
