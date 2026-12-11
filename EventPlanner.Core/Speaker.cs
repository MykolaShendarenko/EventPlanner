namespace EventPlanner.Core;

public record Speaker(
    Guid Id,
    string FullName,
    string Email,
    string Bio);
