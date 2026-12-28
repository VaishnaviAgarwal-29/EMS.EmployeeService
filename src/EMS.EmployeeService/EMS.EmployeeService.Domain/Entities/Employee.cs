using EMS.EmployeeService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Domain.Entities
{
  

    public class Employee
    {
        public Guid Id { get; private set; }

        public string EmployeeCode { get; private set; } = string.Empty;

        public string FirstName { get; private set; } = string.Empty;

        public string LastName { get; private set; } = string.Empty;

        public string WorkEmail { get; private set; } = string.Empty;

        public string Department { get; private set; } = string.Empty;

        public string Designation { get; private set; } = string.Empty;

        public DateOnly DateOfJoining { get; private set; }

        public Guid? ReportingManagerId { get; private set; }

        public EmployeeStatus Status { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        private Employee() { }

        public Employee(string employeeCode, string firstName,string lastName,string workEmail,string department,string designation,DateOnly dateOfJoining,Guid? reportingManagerId = null)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
                throw new ArgumentException("Employee code is required.");

            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(workEmail))
                throw new ArgumentException("Work email is required.");

            if (dateOfJoining > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ArgumentException("Joining date cannot be in the future.");

            if (reportingManagerId == Guid.Empty)
                throw new ArgumentException("Invalid reporting manager ID.");

            Id = Guid.NewGuid();
            EmployeeCode = employeeCode.Trim();
            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            WorkEmail = workEmail.Trim();
            Department = department.Trim();
            Designation = designation.Trim();
            DateOfJoining = dateOfJoining;
            ReportingManagerId = reportingManagerId;
            Status = EmployeeStatus.Active;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public void UpdateReportingManager(Guid? managerId)
        {
            if (managerId == Id)
                throw new InvalidOperationException(
                    "An employee cannot report to themselves.");

            if (managerId == Guid.Empty)
                throw new ArgumentException("Invalid reporting manager ID.");

            ReportingManagerId = managerId;
        }

        public void Deactivate()
        {
            if (Status == EmployeeStatus.Terminated ||
                Status == EmployeeStatus.Resigned)
            {
                throw new InvalidOperationException(
                    "Cannot deactivate a terminated or resigned employee.");
            }

            Status = EmployeeStatus.Inactive;
        }





        public void UpdateDetails(string firstName,string lastName,string workEmail,string department,string designation,DateOnly dateOfJoining,Guid? reportingManagerId)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(workEmail))
                throw new ArgumentException("Work email is required.");

            if (string.IsNullOrWhiteSpace(department))
                throw new ArgumentException("Department is required.");

            if (string.IsNullOrWhiteSpace(designation))
                throw new ArgumentException("Designation is required.");

            if (dateOfJoining == default)
                throw new ArgumentException("Date of joining is required.");

            if (dateOfJoining > DateOnly.FromDateTime(DateTime.UtcNow))
                throw new ArgumentException("Date of joining cannot be in the future.");

            if (reportingManagerId == Guid.Empty)
                throw new ArgumentException("Reporting manager ID cannot be empty.");

            if (reportingManagerId == Id)
                throw new ArgumentException("Employee cannot report to themselves.");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            WorkEmail = workEmail.Trim();
            Department = department.Trim();
            Designation = designation.Trim();
            DateOfJoining = dateOfJoining;
            ReportingManagerId = reportingManagerId;
        }


    }



}














