using EMS.EmployeeService.Application.Employees.Queries;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Validators
{


    public class GetEmployeesQueryValidator : AbstractValidator<GetEmployeesQuery>
    {
        public GetEmployeesQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than zero.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100)
                .WithMessage("Page size must be between 1 and 100.");

            RuleFor(x => x.SortBy)
                .Must(sortBy => new[]
                {
                "firstname",
                "lastname",
                "employeecode",
                "department"
                }.Contains(sortBy.Trim().ToLowerInvariant()))
                .WithMessage("Invalid sorting field.");

            RuleFor(x => x.SortDirection)
                .Must(direction =>
                    direction.Trim().Equals("asc", StringComparison.OrdinalIgnoreCase) ||
                    direction.Trim().Equals("desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sort direction must be asc or desc.");
        }
    }

}








