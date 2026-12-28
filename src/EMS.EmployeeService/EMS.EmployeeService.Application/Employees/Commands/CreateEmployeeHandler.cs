using EMS.EmployeeService.Application.Employees.DTOs;
using EMS.EmployeeService.Application.Interfaces;
using EMS.EmployeeService.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Commands
{
    public class CreateEmployeeHandler
    {
        private readonly IEmployeeRepository _employeeRepository;

        private readonly IValidator<CreateEmployeeCommand> _validator;

        //public CreateEmployeeHandler(IEmployeeRepository employeeRepository)
        //{
        //    _employeeRepository = employeeRepository;
        //}



        public CreateEmployeeHandler(IEmployeeRepository employeeRepository, IValidator<CreateEmployeeCommand> validator)
        {
            _employeeRepository = employeeRepository;
            _validator = validator;
        }


        public async Task<EmployeeResponse> HandleAsync(
            CreateEmployeeCommand command,
            CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(command, cancellationToken);

            //if (!validationResult.IsValid)
            //{
            //    var errors = validationResult.Errors
            //        .Select(e => e.ErrorMessage)
            //        .ToList();

            //    throw new ValidationException(validationResult.Errors);
            //}

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            // Check duplicate employee code
            bool codeExists =
                await _employeeRepository.ExistsByEmployeeCodeAsync(
                    command.EmployeeCode,
                    cancellationToken);

            if (codeExists)
                throw new InvalidOperationException(
                    "Employee code already exists.");

            // Check duplicate email
            bool emailExists =
                await _employeeRepository.ExistsByEmailAsync(
                    command.WorkEmail,
                    cancellationToken);

            if (emailExists)
                throw new InvalidOperationException(
                    "Employee email already exists.");

            // Create Domain entity
            var employee = new Employee(
                command.EmployeeCode,
                command.FirstName,
                command.LastName,
                command.WorkEmail,
                command.Department,
                command.Designation,
                command.DateOfJoining,
                command.ReportingManagerId);

            // Save employee
            await _employeeRepository.AddAsync(
                employee,
                cancellationToken);

            await _employeeRepository.SaveChangesAsync(
                cancellationToken);

            // Convert Domain entity into response DTO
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








