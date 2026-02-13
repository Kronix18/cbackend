namespace CsBackend.Api.DTOs.Stocks;

public record StockDetailDto(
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
    decimal? PERatio,
    decimal? DividendYield = null,
    string? AssetType = null
);
