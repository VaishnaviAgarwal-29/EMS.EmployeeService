

using EMS.EmployeeService.Application.Employees.Commands;
using EMS.EmployeeService.Application.Employees.Queries;
using EMS.EmployeeService.Application.Employees.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EMS.EmployeeService.Application;

public static class DependencyInjectiondotnet 

{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateEmployeeHandler>();


        services.AddValidatorsFromAssemblyContaining<CreateEmployeeCommandValidator>();

        services.AddScoped<UpdateEmployeeHandler>();

        services.AddScoped<DeactivateEmployeeHandler>();

        services.AddScoped<GetEmployeesHandler>();

        return services;
    }
}
