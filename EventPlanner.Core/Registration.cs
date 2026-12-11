namespace EventPlanner.Core;

public enum RegistrationStatus
{
    Active,
    Cancelled
}

public record Registration(
    Guid Id,
    Guid EventId,
    Guid ParticipantId,
    RegistrationStatus Status,
    DateTimeOffset CreatedAt);
