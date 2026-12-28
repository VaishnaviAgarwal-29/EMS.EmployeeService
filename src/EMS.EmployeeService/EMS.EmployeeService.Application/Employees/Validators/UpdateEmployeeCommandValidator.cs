using EMS.EmployeeService.Application.Employees.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Validators
{
    public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(100);

            RuleFor(x => x.WorkEmail)
                .NotEmpty().WithMessage("Work email is required.")
                .EmailAddress().WithMessage("Enter a valid email address.")
                .MaximumLength(256);

            RuleFor(x => x.Department)
                .NotEmpty().WithMessage("Department is required.")
                .MaximumLength(100);

            RuleFor(x => x.Designation)
                .NotEmpty().WithMessage("Designation is required.")
                .MaximumLength(100);

            RuleFor(x => x.DateOfJoining)
                .Must(date => date != default)
                .WithMessage("Date of joining is required.")
                .Must(date => date <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Date of joining cannot be in the future.");

            RuleFor(x => x.ReportingManagerId)
                .Must(id => id == null || id != Guid.Empty)
                .WithMessage("Reporting manager ID cannot be an empty GUID.");
        }
    }

}

