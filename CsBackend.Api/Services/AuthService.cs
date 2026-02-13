using CsBackend.Api.DTOs.Auth;
using CsBackend.Api.DTOs.Users;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services.Interfaces;
using CsBackend.Api.Utilities;
using CsBackend.Api.Factories;

namespace CsBackend.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserFactory _userFactory;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUserRepository userRepository, IUserFactory userFactory, ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _userFactory = userFactory;
        _logger = logger;
    }

    public async Task<UserDto?> RegisterAsync(RegisterUserDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return null;

            var existing = await _userRepository.GetByUsernameAsync(dto.Username);
            if (existing != null)
            {
                _logger.LogWarning("Registration failed: username {Username} already exists", dto.Username);
                return null;
            }

            var hash = PasswordHasher.HashPassword(dto.Password);
            var user = _userFactory.CreateUser(dto.Username, dto.Email, dto.Name, dto.Surname, hash, dto.Role);
            

            await _userRepository.CreateAsync(user);
            _logger.LogInformation("User {Username} registered successfully", dto.Username);

            return MapToDto(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user {Username}", dto.Username);
            return null;
        }
    }

    public async Task<UserDto?> LoginAsync(LoginDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
                return null;

            var user = await _userRepository.GetByUsernameAsync(dto.Username);
            if (user == null)
            {
                _logger.LogWarning("Login failed: user {Username} not found", dto.Username);
                return null;
            }

            if (!PasswordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            {
                _logger.LogWarning("Login failed: invalid password for user {Username}", dto.Username);
                return null;
            }

            _logger.LogInformation("User {Username} logged in successfully", dto.Username);
            return MapToDto(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error logging in user {Username}", dto.Username);
            return null;
        }
    }

    private static UserDto MapToDto(BaseUser user) =>
        new UserDto(
            user.Id.ToString(),
            user.Username,
            user.Email,
            user.Name,
            user.Surname,
            user.GetUserType(),
            user.AccessPlan,
            user.ApiLimitPerDay,
            user.ApiLimitPerMinute,
            user.CreatedAt,
            user.UpdatedAt
        );
}