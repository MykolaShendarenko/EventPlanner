namespace EventPlanner.Api.Dtos;

public record EventStatisticsDto(
    int RegistrationCount,
    int AttendeeCount,
    double? AverageRating);
