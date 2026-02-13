using CsBackend.Api.DTOs.Stocks;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services.Interfaces;
using CsBackend.Api.Services.Strategies;

namespace CsBackend.Api.Services;

public class StockService : IStockService
{
    private readonly ICompanyInfoRepository _companyInfoRepo;
    private readonly ITechnicalDataRepository _technicalDataRepo;
    private readonly ILogger<StockService> _logger;

    public StockService(
        ICompanyInfoRepository companyInfoRepo,
        ITechnicalDataRepository technicalDataRepo,
        ILogger<StockService> logger)
    {
        _companyInfoRepo = companyInfoRepo;
        _technicalDataRepo = technicalDataRepo;
        _logger = logger;
    }

    public async Task<StockDetailDto?> GetStockDataAsync(string symbol)
    {
        try
        {
            var companyInfo = await _companyInfoRepo.GetBySymbolAsync(symbol);
            var stockData = await _technicalDataRepo.GetLatestForSymbolAsync(symbol);
            if (stockData == null) return null;

            return StockTypeStrategyResolver.Instance.Map(companyInfo?.AssetType, companyInfo, stockData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stock data for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<IEnumerable<TechnicalData>> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to)
    {
        try
        {
            // Ensure UTC dates
            var fromUtc = from.Kind == DateTimeKind.Utc ? from : from.ToUniversalTime();
            var toUtc = to.Kind == DateTimeKind.Utc ? to : to.ToUniversalTime();

            return await _technicalDataRepo.GetHistoricalDataAsync(symbol, fromUtc, toUtc);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting historical data");
            return Enumerable.Empty<TechnicalData>();
        }
    }

    public async Task<IEnumerable<StockDetailDto>> GetMultipleStocksAsync(IEnumerable<string> symbols)
    {
        var results = new List<StockDetailDto>();
        foreach (var symbol in symbols)
        {
            var data = await GetStockDataAsync(symbol);
            if (data != null) results.Add(data);
        }
        return results;
    }

    public async Task<IEnumerable<StockDetailDto>> FilterStocksAsync(string? sector = null, string? industry = null)
    {
        try
        {
            var companies = sector != null
                ? await _companyInfoRepo.GetBySectorAsync(sector)
                : industry != null
                    ? await _companyInfoRepo.GetByIndustryAsync(industry)
                    : await _companyInfoRepo.GetAllAsync();

            var results = new List<StockDetailDto>();
            foreach (var company in companies.Take(50))
            {
                var data = await GetStockDataAsync(company.Symbol);
                if (data != null) results.Add(data);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering stocks");
            return Enumerable.Empty<StockDetailDto>();
        }
    }

    public async Task<IEnumerable<StockDetailDto>> GetStocksByIndustryAsync(string industry)
    {
        try
        {
            var companies = await _companyInfoRepo.GetByIndustryAsync(industry);
            var results = new List<StockDetailDto>();
            foreach (var company in companies)
            {
                var data = await GetStockDataAsync(company.Symbol);
                if (data != null) results.Add(data);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting stocks by industry {Industry}", industry);
            return Enumerable.Empty<StockDetailDto>();
        }
    }

}