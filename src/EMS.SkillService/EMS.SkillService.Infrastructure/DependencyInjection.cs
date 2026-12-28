using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Infrastructure.Persistence;
using EMS.SkillService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;



namespace EMS.SkillService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("SkillDatabase")
                ?? throw new InvalidOperationException(
                    "SkillDatabase connection string is missing.");

            services.AddDbContext<SkillDbContext>(
                options => options.UseSqlServer(connectionString));

            services.AddScoped<ISkillRepository, SkillRepository>();

            return services;
        }
    }
}







