using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.Queries
{
    public class GetEmployeesQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public string? Search { get; set; }

        public string SortBy { get; set; } = "firstname";

        public string SortDirection { get; set; } = "asc";
    }

}



