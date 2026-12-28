using EMS.EmployeeService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Commands
{
    public class DeactivateEmployeeHandler
    {
        private readonly IEmployeeRepository _employeeRepository;

        public DeactivateEmployeeHandler(
            IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task HandleAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            // 1. Find employee
            var employee = await _employeeRepository.GetByIdAsync(
                id, cancellationToken);

            if (employee == null)
            {
                throw new KeyNotFoundException("Employee not found.");
            }

            // 2. Check current status
            if (employee.Status != Domain.Enums.EmployeeStatus.Active)
            {
                throw new InvalidOperationException(
                    "Only active employees can be deactivated.");
            }

            // 3. Deactivate employee
            employee.Deactivate();

            // 4. Save changes
            await _employeeRepository.SaveChangesAsync(
                cancellationToken);
        }
    }
}



