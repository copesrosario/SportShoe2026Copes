using FluentValidation;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Validators
{
    public class SportValidator:AbstractValidator<Sport>
    {
        public SportValidator()
        {
            RuleFor(s => s.SportName).NotEmpty().WithMessage("Sport name is required.")
                .MaximumLength(50)
                .MinimumLength(3)
                .WithMessage("Sport name must be between 3 and 50 characters.");
        }
    }
}
