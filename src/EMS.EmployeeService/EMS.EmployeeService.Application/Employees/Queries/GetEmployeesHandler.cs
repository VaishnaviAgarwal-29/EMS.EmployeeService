using EMS.EmployeeService.Application.Employees.DTOs;
using EMS.EmployeeService.Application.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Queries
{
    public class GetEmployeesHandler
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IValidator<GetEmployeesQuery> _validator;

        public GetEmployeesHandler(
            IEmployeeRepository employeeRepository,
            IValidator<GetEmployeesQuery> validator)
        {
            _employeeRepository = employeeRepository;
            _validator = validator;
        }

        public async Task<EmployeePagedResponse> HandleAsync(
            GetEmployeesQuery query,
            CancellationToken cancellationToken)
        {
            // 1. Validate request.
            await _validator.ValidateAndThrowAsync(query, cancellationToken);

            // 2. Fetch paginated employees.
            var (employees, totalRecords) =
                await _employeeRepository.GetPagedAsync(query, cancellationToken);

            // 3. Map entities to response DTOs.
            var employeeResponses = employees.Select(e => new EmployeeResponse
            {
                Id = e.Id,
                EmployeeCode = e.EmployeeCode,
                FirstName = e.FirstName,
                LastName = e.LastName,
                WorkEmail = e.WorkEmail,
                Department = e.Department,
                Designation = e.Designation,
                DateOfJoining = e.DateOfJoining,
                ReportingManagerId = e.ReportingManagerId,
                Status = e.Status
            }).ToList();

            // 4. Calculate pagination details.
            return new EmployeePagedResponse
            {
                Employees = employeeResponses,
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(
                    totalRecords / (double)query.PageSize)
            };
        }
    }
}



