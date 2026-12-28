using EMS.EmployeeService.Application.Employees.Queries;
using EMS.EmployeeService.Application.Interfaces;
using EMS.EmployeeService.Domain.Entities;
using EMS.EmployeeService.Domain.Enums;
using EMS.EmployeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;

        public EmployeeRepository(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Employee employee,CancellationToken cancellationToken)
        {
            await _context.Employees.AddAsync(
                employee, cancellationToken);
        }

        public async Task<Employee?> GetByIdAsync(Guid id,CancellationToken cancellationToken)
        {
            return await _context.Employees
                .FirstOrDefaultAsync(
                    e => e.Id == id, cancellationToken);
        }

        //public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken)
        //{
        //    return await _context.Employees
        //        .AsNoTracking()
        //        .OrderBy(e => e.EmployeeCode)
        //        .ToListAsync(cancellationToken);
        //}



        public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(e =>
                    e.Status == EmployeeStatus.Active ||
                    e.Status == EmployeeStatus.OnNotice)
                .OrderBy(e => e.FirstName)
                .ToListAsync(cancellationToken);
        }


        public async Task<bool> ExistsByEmployeeCodeAsync(string employeeCode,CancellationToken cancellationToken)
        {
            return await _context.Employees
                .AnyAsync(
                    e => e.EmployeeCode == employeeCode,
                    cancellationToken);
        }

        public async Task<bool> ExistsByEmailAsync(string email,CancellationToken cancellationToken)
        {
            return await _context.Employees
                .AnyAsync(
                    e => e.WorkEmail == email,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }




        public async Task<(IReadOnlyList<Employee> Employees, int TotalRecords)> GetPagedAsync(
            GetEmployeesQuery query,
            CancellationToken cancellationToken)
        {
            // 1. Start with active and on-notice employees only.
            IQueryable<Employee> employees = _context.Employees
                .AsNoTracking()
                .Where(e => e.Status == EmployeeStatus.Active ||
                            e.Status == EmployeeStatus.OnNotice);

            // 2. Apply search if provided.
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                employees = employees.Where(e =>
                    e.EmployeeCode.Contains(search) ||
                    e.FirstName.Contains(search) ||
                    e.LastName.Contains(search) ||
                    e.WorkEmail.Contains(search) ||
                    e.Department.Contains(search) ||
                    e.Designation.Contains(search));
            }

            // 3. Count matching records before pagination.
            int totalRecords = await employees.CountAsync(cancellationToken);

            // 4. Apply sorting.
            employees = query.SortBy.Trim().ToLowerInvariant() switch
            {
                "firstname" => query.SortDirection == "desc"
                    ? employees.OrderByDescending(e => e.FirstName).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.FirstName).ThenBy(e => e.Id),

                "lastname" => query.SortDirection == "desc"
                    ? employees.OrderByDescending(e => e.LastName).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.LastName).ThenBy(e => e.Id),

                "employeecode" => query.SortDirection == "desc"
                    ? employees.OrderByDescending(e => e.EmployeeCode).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.EmployeeCode).ThenBy(e => e.Id),

                "department" => query.SortDirection == "desc"
                    ? employees.OrderByDescending(e => e.Department).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.Department).ThenBy(e => e.Id),

                _ => employees.OrderBy(e => e.FirstName).ThenBy(e => e.Id)
            };

            // 5. Apply pagination and execute the query.
            var result = await employees
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

            return (result, totalRecords);
        }

    }
}








