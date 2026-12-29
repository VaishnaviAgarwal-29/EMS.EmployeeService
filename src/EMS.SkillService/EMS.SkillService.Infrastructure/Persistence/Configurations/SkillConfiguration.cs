using EMS.SkillService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Infrastructure.Persistence.Configurations
{
    public class SkillConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.ToTable("Skills");

            // Primary key
            builder.HasKey(s => s.Id);

            // Skill name
            builder.Property(s => s.Name)
                .HasMaxLength(100)
                .IsRequired();

            // Unique skill name
            builder.HasIndex(s => s.Name)
                .IsUnique();

            // Description
            builder.Property(s => s.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // Active status
            builder.Property(s => s.IsActive)
                .IsRequired();

            // Created date
            builder.Property(s => s.CreatedAtUtc)
                .IsRequired();
        }
    }
}



