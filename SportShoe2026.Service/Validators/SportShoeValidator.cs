using FluentValidation;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Validators
{
    public class SportShoeValidator : AbstractValidator<SportShoe>
    {
        public SportShoeValidator()
        {
            RuleFor(s => s.Model)
                .NotEmpty();

            RuleFor(s => s.Price)
                .GreaterThan(0);

            RuleFor(s => s.BrandId)
               .GreaterThan(0);

            RuleFor(s => s.GenreId)
                .GreaterThan(0);

            RuleFor(s => s.SportId)
                .GreaterThan(0);
        }
    }
}
