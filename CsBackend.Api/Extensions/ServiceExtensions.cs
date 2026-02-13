using CsBackend.Api.Repositories;
using CsBackend.Api.Factories;
using CsBackend.Api.Repositories.Interfaces;
using CsBackend.Api.Services;
using CsBackend.Api.Services.Interfaces;

namespace CsBackend.Api.Extensions;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IStockService, StockService>();
        services.AddScoped<IIndicatorService, IndicatorService>();
        services.AddScoped<IUserFactory, UserFactory>();
        
        services.AddScoped<IUserRepository, UserRepositoryDb>();
        services.AddScoped<ITechnicalDataRepository, TechnicalDataRepository>();
        services.AddScoped<ICompanyInfoRepository, CompanyInfoRepository>();

        return services;
    }
}