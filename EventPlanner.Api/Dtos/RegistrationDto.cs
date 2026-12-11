using EventPlanner.Core;

namespace EventPlanner.Api.Dtos;

public record RegistrationRequestDto(
    Guid EventId,
    Guid ParticipantId,
    RegistrationStatus Status,
    DateTimeOffset CreatedAt);

public record RegistrationDto(
    Guid Id,
    Guid EventId,
    Guid ParticipantId,
    RegistrationStatus Status,
    DateTimeOffset CreatedAt);
