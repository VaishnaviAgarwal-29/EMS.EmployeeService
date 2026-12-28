using EMS.EmployeeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.EmployeeService.Infrastructure.Persistence.Configurations
{
    public class EmployeeConfiguration
     : IEntityTypeConfiguration<Employee>
    {
        public void Configure(
            EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.EmployeeCode)
                .HasMaxLength(30)
                .IsRequired();

            builder.HasIndex(e => e.EmployeeCode)
                .IsUnique();

            builder.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.WorkEmail)
                .HasMaxLength(256)
                .IsRequired();

            builder.HasIndex(e => e.WorkEmail)
                .IsUnique();

            builder.Property(e => e.Department)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Designation)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.DateOfJoining)
                .HasColumnType("date")
                .IsRequired();

            builder.Property(e => e.Status)
                .HasConversion<int>()
                .IsRequired();

            builder.Property(e => e.CreatedAtUtc)
                .IsRequired();
        }
    }
}




