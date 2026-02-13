namespace CsBackend.Api.DTOs.Auth;

public record LoginDto(
    string Username,
    string Password
);