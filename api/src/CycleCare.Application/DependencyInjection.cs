using CycleCare.Application.Interfaces;
using CycleCare.Application.Services;
using CycleCare.Application.Validation;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CycleCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICycleService, CycleService>();
        services.AddScoped<IDailyLogService, DailyLogService>();
        services.AddScoped<IPredictionService, PredictionService>();
        services.AddScoped<IAccountService, AccountService>();

        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        return services;
    }
}
