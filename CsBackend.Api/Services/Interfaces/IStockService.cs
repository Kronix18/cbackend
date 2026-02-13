using CsBackend.Api.DTOs.Stocks;
using CsBackend.Api.Models;

namespace CsBackend.Api.Services.Interfaces;

public interface IStockService
{
    Task<StockDetailDto?> GetStockDataAsync(string symbol);
    Task<IEnumerable<TechnicalData>> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to);
    Task<IEnumerable<StockDetailDto>> GetMultipleStocksAsync(IEnumerable<string> symbols);
    Task<IEnumerable<StockDetailDto>> FilterStocksAsync(string? sector = null, string? industry = null);
    Task<IEnumerable<StockDetailDto>> GetStocksByIndustryAsync(string industry);
}