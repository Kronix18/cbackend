using CsBackend.Api.DTOs;

namespace CsBackend.Api.Services.Interfaces;

public interface IIndicatorService
{
    Task<decimal?> CalculateSMAAsync(string symbol, int period);
    Task<decimal?> CalculateEMAAsync(string symbol, int period);
    
}