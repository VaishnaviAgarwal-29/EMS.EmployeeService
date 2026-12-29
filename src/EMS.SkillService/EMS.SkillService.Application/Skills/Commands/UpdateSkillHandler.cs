using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Application.Skills.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Commands
{
    public class UpdateSkillHandler
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IValidator<UpdateSkillCommand> _validator;

        public UpdateSkillHandler(
            ISkillRepository skillRepository,
            IValidator<UpdateSkillCommand> validator)
        {
            _skillRepository = skillRepository;
            _validator = validator;
        }

        public async Task<SkillResponse> HandleAsync(
            UpdateSkillCommand command,
            CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(
                command, cancellationToken);

            var skill = await _skillRepository.GetByIdAsync(
                command.Id, cancellationToken);

            if (skill is null)
                throw new KeyNotFoundException("Skill not found.");

            if (await _skillRepository.ExistsByNameAsync(
                command.Name.Trim(), command.Id, cancellationToken))
            {
                throw new InvalidOperationException(
                    "Another skill with this name already exists.");
            }

            skill.UpdateDetails(command.Name, command.Description);

            await _skillRepository.SaveChangesAsync(cancellationToken);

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



