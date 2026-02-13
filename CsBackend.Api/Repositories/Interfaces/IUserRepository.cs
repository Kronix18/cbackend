using CsBackend.Api.Models;

namespace CsBackend.Api.Repositories.Interfaces;

public interface IUserRepository
{
    Task CreateAsync(BaseUser user);
    Task<BaseUser?> GetByIdAsync(Guid id);
    Task<BaseUser?> GetByUsernameAsync(string username);
    Task<IEnumerable<BaseUser>> GetAllAsync();
    Task UpdateAsync(BaseUser user);
    Task DeleteAsync(Guid id);
}