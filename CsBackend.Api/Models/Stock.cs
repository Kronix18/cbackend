namespace CsBackend.Api.Models;

public class Stock : BaseEntity
{
    public required string Symbol { get; set; }
    public required string CompanyName { get; set; }
    public string? Sector { get; set; }
    public string? Industry { get; set; }
    public decimal MarketCap { get; set; }
    public decimal? DividendYield { get; set; }
    public DateTime? DividendDate { get; set; }
}