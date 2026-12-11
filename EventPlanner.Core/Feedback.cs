namespace EventPlanner.Core;

public record Feedback(
    Guid Id,
    Guid RegistrationId,
    int Rating,
    string Comment);
