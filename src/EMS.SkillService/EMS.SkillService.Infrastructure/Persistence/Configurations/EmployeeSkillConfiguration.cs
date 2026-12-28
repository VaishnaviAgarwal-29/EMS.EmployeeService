using EMS.SkillService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Infrastructure.Persistence.Configurations
{
    public class EmployeeSkillConfiguration : IEntityTypeConfiguration<EmployeeSkill>
    {
        public void Configure(EntityTypeBuilder<EmployeeSkill> builder)
        {
            builder.ToTable("EmployeeSkills");

            // Primary key
            builder.HasKey(es => es.Id);

            // Employee ID
            builder.Property(es => es.EmployeeId)
                .IsRequired();

            // Skill ID
            builder.Property(es => es.SkillId)
                .IsRequired();

            // Experience
            builder.Property(es => es.YearsOfExperience)
                .HasPrecision(4, 2)
                .IsRequired();

            // Proficiency level
            builder.Property(es => es.ProficiencyLevel)
                .HasConversion<int>()
                .IsRequired();

            // Created date
            builder.Property(es => es.CreatedAtUtc)
                .IsRequired();

            // Prevent duplicate skill assignment to same employee
            builder.HasIndex(es => new
            {
                es.EmployeeId,
                es.SkillId
            }).IsUnique();

            // EmployeeSkill -> Skill relationship
            builder.HasOne(es => es.Skill)
                .WithMany()
                .HasForeignKey(es => es.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}


