namespace CsBackend.Api.DTOs.Users;

public record UserDto(
    string Id,
    string Username,
    string Email,
    string Name,
    string Surname,
    string Role,
    string AccessPlan,
    int ApiLimitPerDay,
    int ApiLimitPerMinute,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);