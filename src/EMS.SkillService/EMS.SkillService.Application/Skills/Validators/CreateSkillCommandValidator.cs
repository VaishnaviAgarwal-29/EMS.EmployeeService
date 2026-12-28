using EMS.SkillService.Application.Skills.Commands;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMS.SkillService.Application.Skills.Validators
{
    public class CreateSkillCommandValidator  : AbstractValidator<CreateSkillCommand>
    {
        public CreateSkillCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Skill name is required.")
                .MaximumLength(100)
                .WithMessage("Skill name cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}




