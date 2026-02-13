namespace CsBackend.Api.Models;

public class TechnicalData : BaseEntity
{
    public required string Symbol { get; set; }
    public DateTime Date { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public long Volume { get; set; }
    public decimal Dividend { get; set; } = 0m;
    public decimal Split { get; set; } = 1m;
    public string? Source { get; set; }
}