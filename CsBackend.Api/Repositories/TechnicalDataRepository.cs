using CsBackend.Api.Data;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CsBackend.Api.Repositories;

public class TechnicalDataRepository : ITechnicalDataRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<TechnicalDataRepository> _logger;

    public TechnicalDataRepository(AppDbContext context, ILogger<TechnicalDataRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateAsync(TechnicalData data)
    {
        try
        {
            _context.TechnicalData.Add(data);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Technical data created for {Symbol} on {Date}", data.Symbol, data.Date);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating technical data");
            throw;
        }
    }

    public async Task<TechnicalData?> GetBySymbolAndDateAsync(string symbol, DateTime date)
    {
        try
        {
            // Ensure date is UTC
            var dateUtc = date.Kind == DateTimeKind.Utc ? date : date.ToUniversalTime();
            return await _context.TechnicalData
                .FirstOrDefaultAsync(t => t.Symbol == symbol && t.Date.Date == dateUtc.Date);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting technical data for {Symbol} on {Date}", symbol, date);
            return null;
        }
    }

    public async Task<TechnicalData?> GetLatestForSymbolAsync(string symbol)
    {
        try
        {
            return await _context.TechnicalData
                .Where(t => t.Symbol == symbol)
                .OrderByDescending(t => t.Date)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting latest technical data for {Symbol}", symbol);
            return null;
        }
    }

    public async Task<IEnumerable<TechnicalData>> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to)
    {
        try
        {
            // Ensure dates are UTC
            var fromUtc = from.Kind == DateTimeKind.Utc ? from : from.ToUniversalTime();
            var toUtc = to.Kind == DateTimeKind.Utc ? to : to.ToUniversalTime();

            return await _context.TechnicalData
                .Where(t => t.Symbol == symbol && t.Date >= fromUtc && t.Date <= toUtc)
                .OrderBy(t => t.Date)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting historical data for {Symbol}", symbol);
            return Enumerable.Empty<TechnicalData>();
        }
    }

    public async Task<IEnumerable<TechnicalData>> GetLatestForAllSymbolsAsync()
    {
        try
        {
            return await _context.TechnicalData
                .GroupBy(t => t.Symbol)
                .Select(g => g.OrderByDescending(t => t.Date).First())
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting latest data for all symbols");
            return Enumerable.Empty<TechnicalData>();
        }
    }

    public async Task<IEnumerable<TechnicalData>> GetBySymbolAsync(string symbol, int limit = 100)
    {
        try
        {
            return await _context.TechnicalData
                .Where(t => t.Symbol == symbol)
                .OrderByDescending(t => t.Date)
                .Take(limit)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting data for {Symbol}", symbol);
            return Enumerable.Empty<TechnicalData>();
        }
    }

    public async Task UpdateAsync(TechnicalData data)
    {
        try
        {
            _context.TechnicalData.Update(data);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Technical data updated for {Symbol} on {Date}", data.Symbol, data.Date);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating technical data");
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var data = await _context.TechnicalData.FindAsync(id);
            if (data != null)
            {
                _context.TechnicalData.Remove(data);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Technical data {Id} deleted", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting technical data");
            throw;
        }
    }

    public async Task BulkInsertAsync(IEnumerable<TechnicalData> data)
    {
        try
        {
            _context.TechnicalData.AddRange(data);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Bulk inserted {Count} technical data records", data.Count());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error bulk inserting technical data");
            throw;
        }
    }
}