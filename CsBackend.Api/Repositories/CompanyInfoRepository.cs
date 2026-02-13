using CsBackend.Api.Data;
using CsBackend.Api.Models;
using CsBackend.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CsBackend.Api.Repositories;

public class CompanyInfoRepository : ICompanyInfoRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<CompanyInfoRepository> _logger;

    public CompanyInfoRepository(AppDbContext context, ILogger<CompanyInfoRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CreateAsync(CompanyInfo info)
    {
        try
        {
            _context.Add(info);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Company info created for symbol {Symbol}", info.Symbol);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating company info for {Symbol}", info.Symbol);
            throw;
        }
    }

    public async Task<CompanyInfo?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _context.Set<CompanyInfo>().FirstOrDefaultAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company info by id {Id}", id);
            return null;
        }
    }

    public async Task<CompanyInfo?> GetBySymbolAsync(string symbol)
    {
        try
        {
            return await _context.Set<CompanyInfo>()
                .FirstOrDefaultAsync(c => c.Symbol == symbol);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company info for symbol {Symbol}", symbol);
            return null;
        }
    }

    public async Task<IEnumerable<CompanyInfo>> GetBySectorAsync(string sector)
    {
        try
        {
            return await _context.Set<CompanyInfo>()
                .Where(c => c.Sector == sector)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company info by sector {Sector}", sector);
            return Enumerable.Empty<CompanyInfo>();
        }
    }

    public async Task<IEnumerable<CompanyInfo>> GetByIndustryAsync(string industry)
    {
        try
        {
            return await _context.Set<CompanyInfo>()
                .Where(c => c.Industry == industry)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting company info by industry {Industry}", industry);
            return Enumerable.Empty<CompanyInfo>();
        }
    }

    public async Task<IEnumerable<CompanyInfo>> GetAllAsync()
    {
        try
        {
            return await _context.Set<CompanyInfo>().ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all company info");
            return Enumerable.Empty<CompanyInfo>();
        }
    }

    public async Task UpdateAsync(CompanyInfo info)
    {
        try
        {
            _context.Update(info);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Company info updated for symbol {Symbol}", info.Symbol);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating company info for {Symbol}", info.Symbol);
            throw;
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        try
        {
            var company = await _context.Set<CompanyInfo>().FirstOrDefaultAsync(c => c.Id == id);
            if (company != null)
            {
                _context.Remove(company);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Company info deleted with id {Id}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting company info with id {Id}", id);
            throw;
        }
    }
}
