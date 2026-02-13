using CsBackend.Api.Data;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services.Interfaces;
using System.Text.Json;

namespace CsBackend.Api.Services;

public class YahooFinanceProvider : IStockDataProvider
{
    private readonly ILogger<YahooFinanceProvider> _logger;
    private readonly ITechnicalDataRepository _technicalDataRepo;
    private readonly ICompanyInfoRepository _companyInfoRepo;
    private readonly HttpClient _httpClient;

    public string ProviderName => "YahooFinance";

    public YahooFinanceProvider(
        ILogger<YahooFinanceProvider> logger,
        ITechnicalDataRepository technicalDataRepo,
        ICompanyInfoRepository companyInfoRepo,
        HttpClient httpClient)
    {
        _logger = logger;
        _technicalDataRepo = technicalDataRepo;
        _companyInfoRepo = companyInfoRepo;
        _httpClient = httpClient;
    }

    public async Task<StockData?> GetStockDataAsync(string symbol)
    {
        try
        {
            _logger.LogInformation("Fetching stock data for {Symbol}", symbol);
            
            // Try to get from database first
            var latest = await _technicalDataRepo.GetLatestForSymbolAsync(symbol);
            
            // If data is recent (today or yesterday), return it
            if (latest != null && (latest.Date.Date == DateTime.UtcNow.Date || latest.Date.Date == DateTime.UtcNow.AddDays(-1).Date))
            {
                _logger.LogInformation("Found recent data for {Symbol} in database", symbol);
                return MapToStockData(latest);
            }

            // Data is missing or stale, try Yahoo Finance
            _logger.LogInformation("Database data missing or stale for {Symbol}, fetching from Yahoo Finance", symbol);
            var yahooData = await FetchFromYahooFinanceAsync(symbol);
            
            if (yahooData != null && yahooData.Any())
            {
                _logger.LogInformation("Got data from Yahoo Finance for {Symbol}", symbol);
                return yahooData.First();
            }

            // Fallback to existing database data if available
            if (latest != null)
            {
                _logger.LogWarning("Yahoo Finance failed for {Symbol}, falling back to database data", symbol);
                return MapToStockData(latest);
            }

            _logger.LogWarning("No data available for symbol {Symbol} from any source", symbol);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching stock data for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<IEnumerable<StockData>> GetMultipleAsync(IEnumerable<string> symbols)
    {
        var results = new List<StockData>();
        var symbolList = symbols.ToList();
        
        _logger.LogInformation("Fetching data for {Count} symbols", symbolList.Count);
        
        foreach (var symbol in symbolList)
        {
            var data = await GetStockDataAsync(symbol);
            if (data != null) results.Add(data);
        }
        
        return results;
    }

    public async Task<IEnumerable<StockData>> GetHistoricalAsync(string symbol, DateTime from, DateTime to)
    {
        try
        {
            // Ensure UTC
            var fromUtc = from.Kind == DateTimeKind.Utc ? from : from.ToUniversalTime();
            var toUtc = to.Kind == DateTimeKind.Utc ? to : to.ToUniversalTime();

            _logger.LogInformation("Fetching historical data for {Symbol} from {From} to {To}", symbol, fromUtc, toUtc);
            
            var data = await _technicalDataRepo.GetHistoricalDataAsync(symbol, fromUtc, toUtc);
            var results = new List<StockData>(data.Count());
            
            foreach (var record in data)
            {
                results.Add(MapToStockData(record));
            }

            // If missing data for the requested range, try Yahoo Finance
            if (results.Count == 0 || (results.Any() && results.Last().Date < toUtc))
            {
                _logger.LogInformation("Incomplete historical data for {Symbol}, attempting Yahoo Finance fetch", symbol);
                var yahooData = await FetchFromYahooFinanceAsync(symbol, fromUtc, toUtc);
                
                if (yahooData != null && yahooData.Any())
                {
                    _logger.LogInformation("Got {Count} records from Yahoo Finance for {Symbol}", yahooData.Count, symbol);
                    results.AddRange(yahooData);
                }
            }

            _logger.LogInformation("Retrieved {Count} historical records for {Symbol}", results.Count, symbol);
            return results.OrderBy(r => r.Date);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching historical data for {Symbol}", symbol);
            return Enumerable.Empty<StockData>();
        }
    }

    private async Task<List<StockData>?> FetchFromYahooFinanceAsync(string symbol, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            // Yahoo Finance API endpoint for historical data
            long period1 = from.HasValue ? (long)(from.Value.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds : (long)(DateTime.UtcNow.AddDays(-30) - new DateTime(1970, 1, 1)).TotalSeconds;
            long period2 = to.HasValue ? (long)(to.Value.ToUniversalTime() - new DateTime(1970, 1, 1)).TotalSeconds : (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;

            var url = $"https://query1.finance.yahoo.com/v7/finance/download/{symbol}?period1={period1}&period2={period2}&interval=1d&events=history";
            
            _logger.LogInformation("Calling Yahoo Finance API for {Symbol}: {Url}", symbol, url);
            
            var response = await _httpClient.GetAsync(url);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Yahoo Finance API returned {StatusCode} for {Symbol}", response.StatusCode, symbol);
                return null;
            }

            var csvContent = await response.Content.ReadAsStringAsync();
            return ParseYahooCsvData(symbol, csvContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching data from Yahoo Finance for {Symbol}", symbol);
            return null;
        }
    }

    private List<StockData> ParseYahooCsvData(string symbol, string csvContent)
    {
        var results = new List<StockData>();
        var lines = csvContent.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        // Skip header
        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Split(',');
            
            if (parts.Length < 6) continue;
            
            try
            {
                if (!DateTime.TryParse(parts[0], out var date)) continue;
                if (!decimal.TryParse(parts[1], out var open)) continue;
                if (!decimal.TryParse(parts[2], out var high)) continue;
                if (!decimal.TryParse(parts[3], out var low)) continue;
                if (!decimal.TryParse(parts[4], out var close)) continue;
                if (!long.TryParse(parts[5], out var volume)) continue;

                // Ensure UTC
                var dateUtc = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Utc);

                results.Add(new StockData
                {
                    Symbol = symbol,
                    Date = dateUtc,
                    Open = open,
                    High = high,
                    Low = low,
                    Close = close,
                    Volume = volume,
                    Source = "YahooFinance"
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse CSV line for {Symbol}: {Line}", symbol, lines[i]);
            }
        }

        _logger.LogInformation("Parsed {Count} records from Yahoo Finance for {Symbol}", results.Count, symbol);
        return results;
    }

    private static StockData MapToStockData(TechnicalData record)
    {
        return new StockData
        {
            Symbol = record.Symbol,
            Date = record.Date,
            Open = record.Open,
            High = record.High,
            Low = record.Low,
            Close = record.Close,
            Volume = record.Volume,
            Source = record.Source
        };
    }
}