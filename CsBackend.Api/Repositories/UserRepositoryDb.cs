using CsBackend.Api.Data;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CsBackend.Api.Repositories;

public class UserRepositoryDb : IUserRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserRepositoryDb> _logger;

    public UserRepositoryDb(AppDbContext context, ILogger<UserRepositoryDb> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateAsync(BaseUser user)
    {
        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User {UserId} created", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    public async Task<BaseUser?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id {UserId}", id);
            return null;
        }
    }

    public async Task<BaseUser?> GetByUsernameAsync(string username)
    {
        try
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by username {Username}", username);
            return null;
        }
    }

    public async Task<IEnumerable<BaseUser>> GetAllAsync()
    {
        try
        {
            return await _context.Users.ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all users");
            return Enumerable.Empty<BaseUser>();
        }
    }

    public async Task UpdateAsync(BaseUser user)
    {
        try
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            _logger.LogInformation("User {UserId} updated", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user");
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var user = await GetByIdAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                _logger.LogInformation("User {UserId} deleted", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user");
            throw;
        }
    }
}
