using EMS.SkillService.Application.Skills.Commands;
using EMS.SkillService.Application.Skills.Queries;
using EMS.SkillService.Application.Skills.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<CreateSkillHandler>();

            services.AddValidatorsFromAssemblyContaining<CreateSkillCommandValidator>();

            services.AddScoped<GetSkillsHandler>();

            services.AddScoped<GetSkillByIdHandler>();

            services.AddScoped<UpdateSkillHandler>();

            services.AddScoped<DeactivateSkillHandler>();

            return services;
        }
    }
}


