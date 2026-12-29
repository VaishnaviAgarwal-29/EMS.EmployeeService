using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Application.Skills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Queries
{
    public class GetSkillsHandler
    {
        private readonly ISkillRepository _skillRepository;

        public GetSkillsHandler(ISkillRepository skillRepository)
        {
            _skillRepository = skillRepository;
        }

        public async Task<IReadOnlyList<SkillResponse>> HandleAsync(
            CancellationToken cancellationToken)
        {
            var skills = await _skillRepository.GetAllAsync(cancellationToken);

            return skills.Select(skill => new SkillResponse
            {
                Id = skill.Id,
                Name = skill.Name,
                Description = skill.Description,
                IsActive = skill.IsActive,
                CreatedAtUtc = skill.CreatedAtUtc
            }).ToList();
        }
    }
}


