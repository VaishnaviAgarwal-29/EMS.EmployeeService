using EMS.SkillService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Domain.Entities
{
    public class EmployeeSkill
    {
        public Guid Id { get; private set; }

        public Guid EmployeeId { get; private set; }

        public Guid SkillId { get; private set; }

        public decimal YearsOfExperience { get; private set; }

        public ProficiencyLevel ProficiencyLevel { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        // Navigation property
        public Skill? Skill { get; private set; }

        // Required by EF Core
        private EmployeeSkill()
        {
        }

        public EmployeeSkill(
            Guid employeeId,
            Guid skillId,
            decimal yearsOfExperience,
            ProficiencyLevel proficiencyLevel)
        {
            if (employeeId == Guid.Empty)
                throw new ArgumentException("Employee ID is required.");

            if (skillId == Guid.Empty)
                throw new ArgumentException("Skill ID is required.");

            if (yearsOfExperience < 0 || yearsOfExperience > 60)
                throw new ArgumentException(
                    "Years of experience must be between 0 and 60.");

            if (!Enum.IsDefined(typeof(ProficiencyLevel), proficiencyLevel))
                throw new ArgumentException("Invalid proficiency level.");

            Id = Guid.NewGuid();
            EmployeeId = employeeId;
            SkillId = skillId;
            YearsOfExperience = yearsOfExperience;
            ProficiencyLevel = proficiencyLevel;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public void UpdateSkillDetails(
            decimal yearsOfExperience,
            ProficiencyLevel proficiencyLevel)
        {
            if (yearsOfExperience < 0 || yearsOfExperience > 60)
                throw new ArgumentException(
                    "Years of experience must be between 0 and 60.");

            if (!Enum.IsDefined(typeof(ProficiencyLevel), proficiencyLevel))
                throw new ArgumentException("Invalid proficiency level.");

            YearsOfExperience = yearsOfExperience;
            ProficiencyLevel = proficiencyLevel;
        }
    }
}





