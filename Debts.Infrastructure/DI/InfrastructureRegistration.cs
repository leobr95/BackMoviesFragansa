using Debts.Application.Interfaces;
using Debts.Application.Services;
using Debts.Domain.Interfaces;
using Debts.Infrastructure.EF;
using Debts.Infrastructure.EF.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Debts.Infrastructure.DI;
public static class InfrastructureRegistration
{
    public static IServiceCollection AddDebtsApplicationCore(this IServiceCollection services)
    {
        services.AddScoped<IDebtService, DebtService>();
        return services;
    }
    public static IServiceCollection AddDebtsData(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddDbContext<DebtsDbContext>(o => o.UseNpgsql(cfg.GetConnectionString("DebtsDb")));
        services.AddScoped<IDebtRepository, EfDebtRepository>();
        return services;
    }
}
