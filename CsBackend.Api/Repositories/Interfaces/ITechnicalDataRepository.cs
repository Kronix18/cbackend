using CsBackend.Api.Models;

namespace CsBackend.Api.Repositories.Interfaces;

public interface ITechnicalDataRepository
{
    Task CreateAsync(TechnicalData data);
    Task<TechnicalData?> GetBySymbolAndDateAsync(string symbol, DateTime date);
    Task<TechnicalData?> GetLatestForSymbolAsync(string symbol);
    Task<IEnumerable<TechnicalData>> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to);
    Task<IEnumerable<TechnicalData>> GetLatestForAllSymbolsAsync();
    Task<IEnumerable<TechnicalData>> GetBySymbolAsync(string symbol, int limit = 100);
    Task UpdateAsync(TechnicalData data);
    Task DeleteAsync(Guid id);
    Task BulkInsertAsync(IEnumerable<TechnicalData> data);
}