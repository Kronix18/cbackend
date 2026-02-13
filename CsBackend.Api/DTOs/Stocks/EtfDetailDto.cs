namespace CsBackend.Api.DTOs.Stocks;

public record EtfDetailDto(
    string Symbol,
    string CompanyName,
    decimal CurrentPrice,
    decimal Open,
    decimal High,
    decimal Low,
    long Volume,
    string? Sector,
    string? Industry,
    decimal MarketCap,
    decimal? DividendYield = null,
    string? AssetType = "ETF",
    string? FundFamily = null,
    decimal? ExpenseRatio = null
) : StockDetailDto(
    Symbol,
    CompanyName,
    CurrentPrice,
    Open,
    High,
    Low,
    Volume,
    Sector,
    Industry,
    MarketCap,
    null,
    DividendYield,
    AssetType
);
