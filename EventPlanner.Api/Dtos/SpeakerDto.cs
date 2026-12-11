namespace EventPlanner.Api.Dtos;

public record SpeakerRequestDto(
    string FullName,
    string Email,
    string Bio);

public record SpeakerDto(
    Guid Id,
    string FullName,
    string Email,
    string Bio);
