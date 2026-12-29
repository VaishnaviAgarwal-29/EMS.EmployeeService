using EMS.SkillService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Interfaces
{
    public interface ISkillRepository
    {
        Task AddAsync(Skill skill, CancellationToken cancellationToken);

        Task<Skill?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<Skill>> GetAllAsync(
            CancellationToken cancellationToken);

        Task<bool> ExistsByNameAsync(
            string name,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);


        Task<bool> ExistsByNameAsync(
             string name,
            Guid excludeSkillId,
            CancellationToken cancellationToken);
    }
}


