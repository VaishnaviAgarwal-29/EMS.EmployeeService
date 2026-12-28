using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Application.Employees.DTOs
{
    public class EmployeePagedResponse
    {
        public IReadOnlyList<EmployeeResponse> Employees { get; set; }
            = Array.Empty<EmployeeResponse>();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecords { get; set; }

        public int TotalPages { get; set; }
    }
}


