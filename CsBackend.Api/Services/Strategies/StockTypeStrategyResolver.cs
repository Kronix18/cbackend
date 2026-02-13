using CsBackend.Api.DTOs.Stocks;
using CsBackend.Api.Models;

namespace CsBackend.Api.Services.Strategies;

public sealed class StockTypeStrategyResolver
{
    private static readonly Lazy<StockTypeStrategyResolver> LazyInstance = new(() => new StockTypeStrategyResolver());

    public static StockTypeStrategyResolver Instance => LazyInstance.Value;

    private StockTypeStrategyResolver()
    {
    }

    public StockDetailDto Map(string? assetType, CompanyInfo? companyInfo, TechnicalData stockData)
    {
        var normalizedType = assetType?.Trim().ToLowerInvariant();

        return normalizedType switch
        {
            "etf" => MapEtf(companyInfo, stockData),
            "stock" => MapStock(companyInfo, stockData),
            _ => MapDefault(companyInfo, stockData)
        };
    }

    private static StockDetailDto MapStock(CompanyInfo? companyInfo, TechnicalData stockData)
    {
        return new StockDetailDto(
            stockData.Symbol,
            companyInfo?.Name ?? stockData.Symbol,
            stockData.Close,
            stockData.Open,
            stockData.High,
            stockData.Low,
            stockData.Volume,
            companyInfo?.Sector,
            companyInfo?.Industry,
            companyInfo?.MarketCap ?? 0,
            companyInfo?.PERatio,
            companyInfo?.DividendYield,
            "Stock"
        );
    }

    private static StockDetailDto MapEtf(CompanyInfo? companyInfo, TechnicalData stockData)
    {
        return new EtfDetailDto(
            stockData.Symbol,
            companyInfo?.Name ?? stockData.Symbol,
            stockData.Close,
            stockData.Open,
            stockData.High,
            stockData.Low,
            stockData.Volume,
            companyInfo?.Sector,
            companyInfo?.Industry,
            companyInfo?.MarketCap ?? 0,
            companyInfo?.DividendYield,
            "ETF",
            null,
            null
        );
    }

    private static StockDetailDto MapDefault(CompanyInfo? companyInfo, TechnicalData stockData)
    {
        var resolvedType = string.IsNullOrWhiteSpace(companyInfo?.AssetType) ? "Stock" : companyInfo!.AssetType!;
        return new StockDetailDto(
            stockData.Symbol,
            companyInfo?.Name ?? stockData.Symbol,
            stockData.Close,
            stockData.Open,
            stockData.High,
            stockData.Low,
            stockData.Volume,
            companyInfo?.Sector,
            companyInfo?.Industry,
            companyInfo?.MarketCap ?? 0,
            companyInfo?.PERatio,
            companyInfo?.DividendYield,
            resolvedType
        );
    }
}
