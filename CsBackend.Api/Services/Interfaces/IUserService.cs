using CsBackend.Api.DTOs.Users;

namespace CsBackend.Api.Services.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetByUsernameAsync(string username);
    Task<UserDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<UserDto>> GetAllAsync();
}