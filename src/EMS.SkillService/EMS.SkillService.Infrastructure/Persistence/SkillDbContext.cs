using EMS.SkillService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Infrastructure.Persistence
{
    public class SkillDbContext : DbContext
    {
        public SkillDbContext(
            DbContextOptions<SkillDbContext> options)
            : base(options)
        {
        }

        public DbSet<Skill> Skills => Set<Skill>();

        public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(SkillDbContext).Assembly);
        }
    }
}


