namespace CsBackend.Api.Models;

public class ScreeningCriteria : BaseEntity
{
    public required Guid UserId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public long? MinVolume { get; set; }
    public long? MaxVolume { get; set; }
    
    public decimal? MinRSI { get; set; }
    public decimal? MaxRSI { get; set; }
    public bool? MACDPositive { get; set; }
    public bool? PriceAboveSMA200 { get; set; }
    
    public decimal? MinPERatio { get; set; }
    public decimal? MaxPERatio { get; set; }
    public decimal? MinDividendYield { get; set; }
    
    public string? Sectors { get; set; }
    public string? Industries { get; set; }
    
    public long? MinMarketCap { get; set; }
    public long? MaxMarketCap { get; set; }
    
    public bool IsActive { get; set; } = true;
}