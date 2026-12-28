using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Commands
{
    public class UpdateSkillCommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
