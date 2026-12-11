namespace EventPlanner.Core;

public record Participant(
    Guid Id,
    string FullName,
    string Email);
