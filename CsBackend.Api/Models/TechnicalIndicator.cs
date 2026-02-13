namespace CsBackend.Api.Models;

public class TechnicalIndicator : BaseEntity
{
    public required string Symbol { get; set; }
    public required DateTime Date { get; set; }
    
    public decimal? MACD { get; set; }
    public decimal? ATR { get; set; }
    public decimal? RSI { get; set; }
    
    public decimal? SMA50 { get; set; }
    public decimal? SMA200 { get; set; }
    public decimal? EMA12 { get; set; }
    public decimal? EMA26 { get; set; }
    public decimal? SMA20 { get; set; }
    
    public long? Volume { get; set; }
    public decimal? VWAP { get; set; }
}