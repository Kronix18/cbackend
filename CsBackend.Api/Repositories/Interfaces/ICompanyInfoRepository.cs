using CsBackend.Api.Models;

namespace CsBackend.Api.Repositories.Interfaces;

public interface ICompanyInfoRepository
{
    Task CreateAsync(CompanyInfo info);
    Task<CompanyInfo?> GetByIdAsync(Guid id);
    Task<CompanyInfo?> GetBySymbolAsync(string symbol);
    Task<IEnumerable<CompanyInfo>> GetBySectorAsync(string sector);
    Task<IEnumerable<CompanyInfo>> GetByIndustryAsync(string industry);
    Task<IEnumerable<CompanyInfo>> GetAllAsync();
    Task UpdateAsync(CompanyInfo info);
    Task DeleteAsync(Guid id);
}