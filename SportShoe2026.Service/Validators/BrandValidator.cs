using FluentValidation;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Validators
{
    public class BrandValidator:AbstractValidator<Brand>
    {
        public BrandValidator() 
        { 
            RuleFor(b =>b.BrandName).NotEmpty().WithMessage("Brand name is required.")
                .MaximumLength(50)
                .MinimumLength(3)
                .WithMessage("Brand name must be between 3 and 50 characters.");
        }
    }
}
