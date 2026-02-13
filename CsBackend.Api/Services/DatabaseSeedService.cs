using CsBackend.Api.Data;
using CsBackend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CsBackend.Api.Services
{
    public class DatabaseSeedService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DatabaseSeedService> _logger;

        public DatabaseSeedService(AppDbContext context, ILogger<DatabaseSeedService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Check if data already exists
                if (await _context.CompanyInfo.AnyAsync())
                {
                    _logger.LogInformation("Database already seeded");
                    return;
                }

                // Seed CompanyInfo
                var companies = new List<CompanyInfo>
                {
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "AAPL",
                        Name = "Apple Inc.",
                        Sector = "Technology",
                        Industry = "Consumer Electronics",
                        Website = "https://www.apple.com",
                        Description = "Apple Inc. is an American technology company",
                        AssetType = "Stock",
                        MarketCap = 3000000000000,
                        IPODate = new DateTime(1980, 12, 12, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = 28.5m,
                        EPS = 6.05m,
                        Revenue = 394328000000,
                        DividendYield = 0.004m,
                        DebtToEquity = 1.95m,
                        Country = "United States",
                        Employees = 164000,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "MSFT",
                        Name = "Microsoft Corporation",
                        Sector = "Technology",
                        Industry = "Software",
                        Website = "https://www.microsoft.com",
                        Description = "Microsoft is a technology corporation producing software",
                        AssetType = "Stock",
                        MarketCap = 2800000000000,
                        IPODate = new DateTime(1986, 3, 13, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = 35.2m,
                        EPS = 10.93m,
                        Revenue = 198268000000,
                        DividendYield = 0.008m,
                        DebtToEquity = 0.51m,
                        Country = "United States",
                        Employees = 221000,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "GOOGL",
                        Name = "Alphabet Inc.",
                        Sector = "Technology",
                        Industry = "Internet Services",
                        Website = "https://www.google.com",
                        Description = "Alphabet Inc. is a technology conglomerate",
                        AssetType = "Stock",
                        MarketCap = 2000000000000,
                        IPODate = new DateTime(2004, 8, 19, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = 22.1m,
                        EPS = 5.48m,
                        Revenue = 307394000000,
                        DividendYield = 0m,
                        DebtToEquity = 0.09m,
                        Country = "United States",
                        Employees = 190711,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "AMZN",
                        Name = "Amazon.com Inc.",
                        Sector = "Consumer Cyclical",
                        Industry = "Internet Retail",
                        Website = "https://www.amazon.com",
                        Description = "Amazon is an e-commerce and cloud computing company",
                        AssetType = "Stock",
                        MarketCap = 1800000000000,
                        IPODate = new DateTime(1997, 5, 15, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = 45.8m,
                        EPS = 3.29m,
                        Revenue = 575214000000,
                        DividendYield = 0m,
                        DebtToEquity = 0.61m,
                        Country = "United States",
                        Employees = 1540000,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "NVDA",
                        Name = "NVIDIA Corporation",
                        Sector = "Technology",
                        Industry = "Semiconductors",
                        Website = "https://www.nvidia.com",
                        Description = "NVIDIA designs and manufactures GPUs and AI processors",
                        AssetType = "Stock",
                        MarketCap = 1300000000000,
                        IPODate = new DateTime(1999, 1, 22, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = 65.3m,
                        EPS = 6.19m,
                        Revenue = 60922000000,
                        DividendYield = 0.007m,
                        DebtToEquity = 0.45m,
                        Country = "United States",
                        Employees = 28000,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new CompanyInfo
                    {
                        Id = Guid.NewGuid(),
                        Symbol = "SPY",
                        Name = "SPDR S&P 500 ETF Trust",
                        Sector = null,
                        Industry = null,
                        Website = "https://www.spdrs.com",
                        Description = "ETF tracking the S&P 500 index",
                        AssetType = "ETF",
                        MarketCap = 500000000000,
                        IPODate = new DateTime(1993, 1, 29, 0, 0, 0, DateTimeKind.Utc),
                        PERatio = null,
                        EPS = null,
                        Revenue = null,
                        DividendYield = 0.014m,
                        DebtToEquity = null,
                        Country = "United States",
                        Employees = null,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    }
                };

                await _context.CompanyInfo.AddRangeAsync(companies);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Seeded {Count} companies", companies.Count);

                // Seed TechnicalData for the past 30 days
                var technicalData = new List<TechnicalData>();
                var baseDate = DateTime.UtcNow.AddDays(-30);

                foreach (var company in companies)
                {
                    var currentPrice = company.Symbol switch
                    {
                        "AAPL" => 195.5m,
                        "MSFT" => 425.75m,
                        "GOOGL" => 155.30m,
                        "AMZN" => 182.50m,
                        "NVDA" => 875.25m,
                        "SPY" => 589.65m,
                        _ => 100m
                    };

                    for (int i = 0; i < 30; i++)
                    {
                        var date = baseDate.AddDays(i);
                        var volatility = 0.98m + (decimal)(new Random(i).NextDouble() * 0.04);
                        var open = currentPrice * volatility;
                        var high = open * (1 + 0.02m);
                        var low = open * (1 - 0.02m);
                        var close = (high + low) / 2;
                        var volume = (long)(1000000 + new Random(i * 2).Next(5000000));

                        technicalData.Add(new TechnicalData
                        {
                            Id = Guid.NewGuid(),
                            Symbol = company.Symbol,
                            Date = date,
                            Open = Math.Round(open, 2),
                            High = Math.Round(high, 2),
                            Low = Math.Round(low, 2),
                            Close = Math.Round(close, 2),
                            Volume = volume,
                            Dividend = 0m,
                            Split = 1m,
                            Source = "YahooFinance",
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });

                        currentPrice = close;
                    }
                }

                await _context.TechnicalData.AddRangeAsync(technicalData);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Seeded {Count} technical data records", technicalData.Count);

                // Seed TechnicalIndicators
                var indicators = new List<TechnicalIndicator>();
                foreach (var data in technicalData)
                {
                    indicators.Add(new TechnicalIndicator
                    {
                        Id = Guid.NewGuid(),
                        Symbol = data.Symbol,
                        Date = data.Date,
                        RSI = (decimal)(40 + new Random(data.Symbol.GetHashCode()).NextDouble() * 20),
                        MACD = (decimal)((new Random(data.Symbol.GetHashCode() + 1).NextDouble() - 0.5) * 2),
                        SMA50 = data.Close,
                        SMA200 = data.Close * 1.05m,
                        ATR = data.Close * 0.02m,
                        EMA12 = data.Close,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                await _context.TechnicalIndicators.AddRangeAsync(indicators);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Seeded {Count} technical indicators", indicators.Count);

                _logger.LogInformation("Database seeding completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error seeding database");
                throw;
            }
        }
    }
}
