using CsBackend.Api.DTOs.Users;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services.Interfaces;
using CsBackend.Api.Models;

namespace CsBackend.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository userRepository, ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<UserDto?> GetByUsernameAsync(string username)
    {
        try
        {
            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null)
            {
                _logger.LogWarning("User {Username} not found", username);
                return null;
            }

            return MapToDto(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {Username}", username);
            return null;
        }
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        try
        {
            var users = await _userRepository.GetAllAsync();
            var results = new List<UserDto>();
            foreach (var user in users)
            {
                results.Add(MapToDto(user));
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return Enumerable.Empty<UserDto>();
        }
    }

    private static UserDto MapToDto(BaseUser user)
    {
        return new UserDto(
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
}