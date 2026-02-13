using CsBackend.Api.DTOs.Auth;
using CsBackend.Api.DTOs.Users;

namespace CsBackend.Api.Services.Interfaces;

public interface IAuthService
{
    Task<UserDto?> LoginAsync(LoginDto loginDto);
    Task<UserDto?> RegisterAsync(RegisterUserDto registerDto);
}