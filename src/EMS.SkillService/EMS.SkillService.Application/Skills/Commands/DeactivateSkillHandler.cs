using EMS.SkillService.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Commands
{
    public class DeactivateSkillHandler
    {
        private readonly ISkillRepository _skillRepository;

        public DeactivateSkillHandler(ISkillRepository skillRepository)
        {
            _skillRepository = skillRepository;
        }

        public async Task HandleAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            var skill = await _skillRepository.GetByIdAsync(
                id, cancellationToken);

            if (skill is null)
                throw new KeyNotFoundException("Skill not found.");

            skill.Deactivate();

            await _skillRepository.SaveChangesAsync(cancellationToken);
        }
    }
}


