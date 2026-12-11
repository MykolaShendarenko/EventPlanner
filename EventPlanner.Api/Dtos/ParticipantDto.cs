namespace EventPlanner.Api.Dtos;

public record ParticipantRequestDto(
    string FullName,
    string Email);

public record ParticipantDto(
    Guid Id,
    string FullName,
    string Email);
