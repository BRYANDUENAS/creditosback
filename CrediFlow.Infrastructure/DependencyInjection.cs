using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Infrastructure.Persistence;
using CrediFlow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrediFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddDbContext<CrediFlowDbContext>(opt =>
            opt.UseSqlServer(cfg.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICrediFlowDbContext>(sp => sp.GetRequiredService<CrediFlowDbContext>());

        services.AddHttpClient<IAIService, GroqAIService>();

        return services;
    }
}
