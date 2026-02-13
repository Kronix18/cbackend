using CsBackend.Api.Data;
using CsBackend.Api.DTOs.Auth;
using CsBackend.Api.DTOs.Stocks;
using CsBackend.Api.DTOs.Users;
using CsBackend.Api.Extensions;
using CsBackend.Api.Services;
using CsBackend.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();

// Database configuration
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("FunctionalTests"));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString)
        .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));
}

builder.Services.AddLogging();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

var authGroup = app.MapGroup("/api/auth").WithName("Auth");

authGroup.MapPost("/register", RegisterUser)
    .WithName("RegisterUser")
    .WithDescription("Register a new user account");

authGroup.MapPost("/login", LoginUser)
    .WithName("LoginUser")
    .WithDescription("Authenticate user with credentials");

var usersGroup = app.MapGroup("/api/users").WithName("Users");

usersGroup.MapGet("/", GetAllUsers)
    .WithName("GetAllUsers")
    .WithDescription("Get all registered users");

usersGroup.MapGet("/{username}", GetUserByUsername)
    .WithName("GetUserByUsername")
    .WithDescription("Get user details by username");

var stocksGroup = app.MapGroup("/api/stocks").WithName("Stocks");

stocksGroup.MapGet("/{symbol}", GetStockData)
    .WithName("GetStockData")
    .WithDescription("Get current stock data by symbol");

stocksGroup.MapPost("/multiple", GetMultipleStocks)
    .WithName("GetMultipleStocks")
    .WithDescription("Get data for multiple stocks");

stocksGroup.MapGet("/{symbol}/history", GetHistoricalData)
    .WithName("GetHistoricalData")
    .WithDescription("Get historical stock data for a date range");

stocksGroup.MapGet("/filter", FilterStocks)
    .WithName("FilterStocks")
    .WithDescription("Filter stocks by sector and/or industry");

stocksGroup.MapGet("/industry/{industry}", GetStocksByIndustry)
    .WithName("GetStocksByIndustry")
    .WithDescription("Get all stocks in a specific industry");

app.Run();

async Task<IResult> RegisterUser(RegisterUserDto dto, IAuthService authService)
{
    var result = await authService.RegisterAsync(dto);
    return result == null 
        ? Results.BadRequest("User already exists or invalid data") 
        : Results.Ok(result);
}

async Task<IResult> LoginUser(LoginDto dto, IAuthService authService)
{
    var result = await authService.LoginAsync(dto);
    return result == null 
        ? Results.Unauthorized() 
        : Results.Ok(result);
}

async Task<IResult> GetAllUsers(IUserService userService)
{
    return Results.Ok(await userService.GetAllAsync());
}

async Task<IResult> GetUserByUsername(string username, IUserService userService)
{
    var user = await userService.GetByUsernameAsync(username);
    return user == null 
        ? Results.NotFound() 
        : Results.Ok(user);
}

async Task<IResult> GetStockData(string symbol, IStockService stockService)
{
    var stock = await stockService.GetStockDataAsync(symbol);
    return stock == null
        ? Results.NotFound($"Stock data not found for symbol: {symbol}")
        : Results.Ok(stock);
}

async Task<IResult> GetMultipleStocks([FromBody] IEnumerable<string> symbols, IStockService stockService)
{
    var stocks = await stockService.GetMultipleStocksAsync(symbols);
    return Results.Ok(stocks);
}

async Task<IResult> GetHistoricalData(string symbol, DateTime from, DateTime to, IStockService stockService)
{
    // Ensure dates are UTC
    var fromUtc = from.Kind == DateTimeKind.Utc ? from : from.ToUniversalTime();
    var toUtc = to.Kind == DateTimeKind.Utc ? to : to.ToUniversalTime();
    
    var data = await stockService.GetHistoricalDataAsync(symbol, fromUtc, toUtc);
    return Results.Ok(data);
}

async Task<IResult> FilterStocks(string? sector, string? industry, IStockService stockService)
{
    var stocks = await stockService.FilterStocksAsync(sector, industry);
    return Results.Ok(stocks);
}

async Task<IResult> GetStocksByIndustry(string industry, IStockService stockService)
{
    var stocks = await stockService.GetStocksByIndustryAsync(industry);
    return Results.Ok(stocks);
}
public partial class Program { }