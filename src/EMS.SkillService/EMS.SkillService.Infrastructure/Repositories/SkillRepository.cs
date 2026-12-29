using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Domain.Entities;
using EMS.SkillService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Infrastructure.Repositories
{
    public class SkillRepository : ISkillRepository
    {
        private readonly SkillDbContext _context;

        public SkillRepository(SkillDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(
            Skill skill,
            CancellationToken cancellationToken)
        {
            await _context.Skills.AddAsync(skill, cancellationToken);
        }

        public async Task<Skill?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            return await _context.Skills
                .FirstOrDefaultAsync(
                    s => s.Id == id,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Skill>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Skills
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken)
        {
            return await _context.Skills
                .AnyAsync(
                    s => s.Name == name,
                    cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }



        public async Task<bool> ExistsByNameAsync(string name,Guid excludeSkillId,CancellationToken cancellationToken)
        {
            return await _context.Skills.AnyAsync(
                s => s.Name == name && s.Id != excludeSkillId,
                cancellationToken);
        }
    }
}





