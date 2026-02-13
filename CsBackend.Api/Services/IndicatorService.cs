using CsBackend.Api.DTOs;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services.Interfaces;

namespace CsBackend.Api.Services;

public class IndicatorService : IIndicatorService
{
    private readonly ITechnicalDataRepository _technicalDataRepo;
    private readonly ILogger<IndicatorService> _logger;
    private const int DEFAULT_LOOKBACK_DAYS = 250;

    public IndicatorService(
        ITechnicalDataRepository technicalDataRepo,
        ILogger<IndicatorService> logger)
    {
        _technicalDataRepo = technicalDataRepo;
        _logger = logger;
    }

    private static List<decimal> CalculateEMA(List<decimal> prices, int period)
    {
        var ema = new List<decimal>();
        var multiplier = 2m / (period + 1m);

        var sma = prices.Take(period).Average();
        ema.Add(sma);

        for (int i = period; i < prices.Count; i++)
        {
            var value = (prices[i] - ema.Last()) * multiplier + ema.Last();
            ema.Add(value);
        }

        return ema;
    }

    public async Task<decimal?> CalculateRSIAsync(string symbol, int period = 14)
    {
        try
        {
            var data = await _technicalDataRepo.GetHistoricalDataAsync(
                symbol, DateTime.UtcNow.AddDays(-DEFAULT_LOOKBACK_DAYS), DateTime.UtcNow);

            if (data.Count() < period + 1)
            {
                _logger.LogWarning("Insufficient data for RSI calculation: {Symbol}", symbol);
                return null;
            }

            var closes = data.OrderBy(d => d.Date).Select(d => d.Close).ToList();

            var gains = 0m;
            var losses = 0m;

            for (int i = 1; i <= period; i++)
            {
                var change = closes[i] - closes[i - 1];
                if (change > 0) gains += change;
                else losses += Math.Abs(change);
            }

            var avgGain = gains / period;
            var avgLoss = losses / period;

            if (avgLoss == 0) return 100m;

            var rs = avgGain / avgLoss;
            var rsi = 100m - (100m / (1m + rs));

            _logger.LogInformation("RSI calculated for {Symbol}: {RSI}", symbol, rsi);
            return rsi;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating RSI for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<decimal?> CalculateSMAAsync(string symbol, int period)
    {
        try
        {
            var data = await _technicalDataRepo.GetHistoricalDataAsync(
                symbol, DateTime.UtcNow.AddDays(-DEFAULT_LOOKBACK_DAYS), DateTime.UtcNow);

            if (data.Count() < period)
            {
                _logger.LogWarning("Insufficient data for SMA: {Symbol}", symbol);
                return null;
            }

            var closes = data.OrderBy(d => d.Date).Select(d => d.Close).ToList();
            var sma = closes.TakeLast(period).Average();

            _logger.LogInformation("SMA{Period} calculated for {Symbol}: {SMA}", period, symbol, sma);
            
            return sma;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating SMA for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<decimal?> CalculateEMAAsync(string symbol, int period)
    {
        try
        {
            var data = await _technicalDataRepo.GetHistoricalDataAsync(
                symbol, DateTime.UtcNow.AddDays(-DEFAULT_LOOKBACK_DAYS), DateTime.UtcNow);

            if (data.Count() < period)
            {
                _logger.LogWarning("Insufficient data for EMA: {Symbol}", symbol);
                return null;
            }

            var closes = data.OrderBy(d => d.Date).Select(d => d.Close).ToList();
            var emas = CalculateEMA(closes, period);
            var ema = emas.Last();

            _logger.LogInformation("EMA{Period} calculated for {Symbol}: {EMA}", period, symbol, ema);
            
            return ema;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating EMA for {Symbol}", symbol);
            return null;
        }
    }
}
