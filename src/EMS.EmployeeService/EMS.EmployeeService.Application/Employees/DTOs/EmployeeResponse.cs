using EMS.EmployeeService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.DTOs
{
    public class EmployeeResponse
    {
        public Guid Id { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string WorkEmail { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;

        public DateOnly DateOfJoining { get; set; }

        public Guid? ReportingManagerId { get; set; }

        public EmployeeStatus Status { get; set; }
    }
}








