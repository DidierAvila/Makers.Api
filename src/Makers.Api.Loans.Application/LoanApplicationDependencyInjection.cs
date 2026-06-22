using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Makers.Api.Loans.Application.Cache;
using Makers.Api.Loans.Application.UseCases.Loans.Commands;
using Makers.Api.Loans.Application.UseCases.Loans.Queries;
using Makers.Api.Infrastructure;

namespace Makers.Api.Loans.Application;

public static class LoanApplicationDependencyInjection
{
    public static IServiceCollection AddLoansApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();

        services.AddScoped<ILoanCacheService, LoanCacheService>();
        services.AddScoped<CreateLoanRequest>();
        services.AddScoped<ApproveLoan>();
        services.AddScoped<RejectLoan>();
        services.AddScoped<GetLoanById>();
        services.AddScoped<GetMyLoans>();
        services.AddScoped<GetAllLoans>();

        services.AddInfrastructure(configuration);
        return services;
    }
}
