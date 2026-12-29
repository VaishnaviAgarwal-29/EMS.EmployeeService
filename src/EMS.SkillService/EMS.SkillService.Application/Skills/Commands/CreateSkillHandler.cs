using EMS.SkillService.Application.Interfaces;
using EMS.SkillService.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;


using EMS.SkillService.Application.Skills.DTOs;




namespace EMS.SkillService.Application.Skills.Commands
{
    //public class CreateSkillHandler
    //{
    //    private readonly ISkillRepository _skillRepository;
    //    private readonly IValidator<CreateSkillCommand> _validator;

    //    public CreateSkillHandler(
    //        ISkillRepository skillRepository,
    //        IValidator<CreateSkillCommand> validator)
    //    {
    //        _skillRepository = skillRepository;
    //        _validator = validator;
    //    }

    //    public async Task<Guid> HandleAsync(
    //        CreateSkillCommand command,
    //        CancellationToken cancellationToken)
    //    {
    //        // 1. Validate incoming request.
    //        await _validator.ValidateAndThrowAsync(
    //            command, cancellationToken);

    //        // 2. Check duplicate skill name.
    //        if (await _skillRepository.ExistsByNameAsync(
    //            command.Name.Trim(), cancellationToken))
    //        {
    //            throw new InvalidOperationException(
    //                "This skill already exists.");
    //        }

    //        // 3. Create domain entity.
    //        var skill = new Skill(
    //            command.Name,
    //            command.Description);

    //        // 4. Save skill.
    //        await _skillRepository.AddAsync(
    //            skill, cancellationToken);

    //        await _skillRepository.SaveChangesAsync(
    //            cancellationToken);

    //        // 5. Return generated skill ID.
    //        return skill.Id;
    //    }
    //}



    public class CreateSkillHandler
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IValidator<CreateSkillCommand> _validator;

        public CreateSkillHandler(
            ISkillRepository skillRepository,
            IValidator<CreateSkillCommand> validator)
        {
            _skillRepository = skillRepository;
            _validator = validator;
        }

        public async Task<SkillResponse> HandleAsync(
            CreateSkillCommand command,
            CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            if (await _skillRepository.ExistsByNameAsync(
                command.Name.Trim(), cancellationToken))
            {
                throw new InvalidOperationException("This skill already exists.");
            }

            var skill = new Skill(command.Name, command.Description);

            await _skillRepository.AddAsync(skill, cancellationToken);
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



