using EMS.EmployeeService.Application.Employees.DTOs;
using EMS.EmployeeService.Application.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Commands
{
    public class UpdateEmployeeHandler
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IValidator<UpdateEmployeeCommand> _validator;

        public UpdateEmployeeHandler(
            IEmployeeRepository employeeRepository,
            IValidator<UpdateEmployeeCommand> validator)
        {
            _employeeRepository = employeeRepository;
            _validator = validator;
        }

        public async Task<EmployeeResponse> HandleAsync(
            Guid id,
            UpdateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            // 1. Validate request
            var validationResult = await _validator.ValidateAsync(
                command, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // 2. Find employee
            var employee = await _employeeRepository.GetByIdAsync(
                id, cancellationToken);

            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }

            // 3. Check duplicate email
            bool emailExists =
                await _employeeRepository.ExistsByEmailAsync(
                    command.WorkEmail, cancellationToken);

            if (emailExists && employee.WorkEmail != command.WorkEmail)
            {
                throw new InvalidOperationException(
                    "Employee email already exists.");
            }

            // 4. Update domain entity
            employee.UpdateDetails(
                command.FirstName,
                command.LastName,
                command.WorkEmail,
                command.Department,
                command.Designation,
                command.DateOfJoining,
                command.ReportingManagerId);

            // 5. Save changes
            await _employeeRepository.SaveChangesAsync(
                cancellationToken);

            // 6. Return response DTO
            return new EmployeeResponse
            {
                Id = employee.Id,
                EmployeeCode = employee.EmployeeCode,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                WorkEmail = employee.WorkEmail,
                Department = employee.Department,
                Designation = employee.Designation,
                DateOfJoining = employee.DateOfJoining,
                ReportingManagerId = employee.ReportingManagerId,
                Status = employee.Status
            };
        }
    }
}










