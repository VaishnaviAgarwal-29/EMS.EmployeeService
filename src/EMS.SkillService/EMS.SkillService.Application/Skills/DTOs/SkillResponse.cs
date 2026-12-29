using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.DTOs
{
    public class SkillResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}

