namespace EventPlanner.Api.Dtos;

public record FeedbackRequestDto(
    Guid RegistrationId,
    int Rating,
    string Comment);

public record FeedbackDto(
    Guid Id,
    Guid RegistrationId,
    int Rating,
    string Comment);
