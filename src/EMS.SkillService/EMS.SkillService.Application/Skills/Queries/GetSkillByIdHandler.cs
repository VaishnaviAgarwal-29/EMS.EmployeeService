using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Application.Skills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Queries
{
    public class GetSkillByIdHandler
    {
        private readonly ISkillRepository _skillRepository;

        public GetSkillByIdHandler(ISkillRepository skillRepository)
        {
            _skillRepository = skillRepository;
        }

        public async Task<SkillResponse> HandleAsync(
            Guid id,
            CancellationToken cancellationToken)
        {
            var skill = await _skillRepository.GetByIdAsync(
                id, cancellationToken);

            if (skill is null)
            {
                throw new KeyNotFoundException("Skill not found.");
            }

            return new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                IsActive = skill.IsActive,
                CreatedAtUtc = skill.CreatedAtUtc
            };
        }
    }
}

