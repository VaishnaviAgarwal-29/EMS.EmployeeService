

using EMS.EmployeeService.Application.Interfaces;
using EMS.EmployeeService.Infrastructure.Persistence;
using EMS.EmployeeService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EMS.EmployeeService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("EmployeeDatabase")
            ?? throw new InvalidOperationException(
                "EmployeeDatabase connection string is missing.");

        services.AddDbContext<EmployeeDbContext>(options =>
            options.UseSqlServer(connectionString));


        services.AddScoped<IEmployeeRepository, EmployeeRepository>();


        return services;
    }
}



