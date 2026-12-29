using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Domain.Entities
{
    public class Skill
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        // Constructor
        private Skill()
        {
            // Required by EF Core
        }

        public Skill(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Skill name is required.");

            if (name.Trim().Length > 100)
                throw new ArgumentException("Skill name cannot exceed 100 characters.");

            if (description?.Length > 500)
                throw new ArgumentException("Description cannot exceed 500 characters.");

            Id = Guid.NewGuid();
            Name = name.Trim();
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();

            IsActive = true;
            CreatedAtUtc = DateTime.UtcNow;
        }

        public void UpdateDetails(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Skill name is required.");

            if (name.Trim().Length > 100)
                throw new ArgumentException("Skill name cannot exceed 100 characters.");

            if (description?.Length > 500)
                throw new ArgumentException("Description cannot exceed 500 characters.");

            Name = name.Trim();
            Description = string.IsNullOrWhiteSpace(description)
                ? null
                : description.Trim();
        }

        public void Deactivate()
        {
            if (!IsActive)
                throw new InvalidOperationException("Skill is already inactive.");

            IsActive = false;
        }

        public void Activate()
        {
            if (IsActive)
                throw new InvalidOperationException("Skill is already active.");

            IsActive = true;
        }
    }
}



