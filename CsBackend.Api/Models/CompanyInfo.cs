namespace CsBackend.Api.Models;

public class CompanyInfo : BaseEntity
{
    public required string Symbol { get; set; }
    public required string Name { get; set; }
    public string? Sector { get; set; }
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public string? Description { get; set; }
    public string? AssetType { get; set; }
    public decimal MarketCap { get; set; }
    public DateTime? IPODate { get; set; }
    public decimal? PERatio { get; set; }
    public decimal? EPS { get; set; }
    public decimal? Revenue { get; set; }
    public decimal? DividendYield { get; set; }
    public decimal? DebtToEquity { get; set; }
    public string? Country { get; set; }
    public int? Employees { get; set; }
}