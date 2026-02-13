namespace CsBackend.Api.DTOs.Screening;

public class ScreeningCriteriaDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public long? MinVolume { get; set; }
    public long? MaxVolume { get; set; }
    
    public decimal? MinRSI { get; set; }
    public decimal? MaxRSI { get; set; }
    public bool? PriceAboveSMA200 { get; set; }
    
    public decimal? MinPERatio { get; set; }
    public decimal? MaxPERatio { get; set; }
    
    public string? Sectors { get; set; }
    public string? Industries { get; set; }
    
    public long? MinMarketCap { get; set; }
    public long? MaxMarketCap { get; set; }
}

public class ScreeningResultDto
{
    public required string Symbol { get; set; }
    public required decimal Price { get; set; }
    public required long Volume { get; set; }
    public decimal? RSI { get; set; }
    public string? Sector { get; set; }
    public decimal MarketCap { get; set; }
    public decimal? PERatio { get; set; }
    public decimal Score { get; set; }
}