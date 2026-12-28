using EMS.EmployeeService.Application.Employees.Queries;
using EMS.EmployeeService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task AddAsync(Employee employee,CancellationToken cancellationToken);

        Task<Employee?> GetByIdAsync(Guid id,CancellationToken cancellationToken);

        Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken);

        Task<bool> ExistsByEmployeeCodeAsync(string employeeCode,CancellationToken cancellationToken);

        Task<bool> ExistsByEmailAsync(string email,CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);

        Task<(IReadOnlyList<Employee> Employees, int TotalRecords)> GetPagedAsync(GetEmployeesQuery query,CancellationToken cancellationToken);

    }
}









