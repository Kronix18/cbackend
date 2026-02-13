namespace CsBackend.Api.Services.Interfaces;

public interface IStockDataProvider
{
    string ProviderName { get; }
    Task<StockData?> GetStockDataAsync(string symbol);
    Task<IEnumerable<StockData>> GetMultipleAsync(IEnumerable<string> symbols);
    Task<IEnumerable<StockData>> GetHistoricalAsync(string symbol, DateTime from, DateTime to);
}

public class StockData
{
    public required string Symbol { get; set; }
    public required DateTime Date { get; set; }
    public required decimal Open { get; set; }
    public required decimal High { get; set; }
    public required decimal Low { get; set; }
    public required decimal Close { get; set; }
    public required long Volume { get; set; }
    public string? Source { get; set; }
}