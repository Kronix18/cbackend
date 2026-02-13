using CsBackend.Api.Models;

namespace CsBackend.Api.Repositories.Interfaces;

public interface IScreeningRepository
{
    Task CreateAsync(ScreeningCriteria criteria);
    Task<ScreeningCriteria?> GetByIdAsync(Guid id);
    Task<IEnumerable<ScreeningCriteria>> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<ScreeningCriteria>> GetActiveAsync(Guid userId);
    Task UpdateAsync(ScreeningCriteria criteria);
    Task DeleteAsync(Guid id);
}