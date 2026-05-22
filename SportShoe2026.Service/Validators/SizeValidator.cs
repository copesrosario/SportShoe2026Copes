using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace SportShoe2026.Service.Validators
{
    public class SizeValidator : AbstractValidator<SIZe>
    {
        public SizeValidator()
        {
            RuleFor(s => s.Number)
            .GreaterThan(0)
            .WithMessage("Size must be greater than 0");

        }
    } 
}