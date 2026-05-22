using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Configurations
{
    public class SportshoeEntityTypeConfiguration : IEntityTypeConfiguration<SportShoe>
    {
        public void Configure(EntityTypeBuilder<SportShoe> builder)
        {
            builder.Property(s => s.Model).IsRequired().HasMaxLength(100);

            builder.Property(s => s.Price).HasColumnType("decimal(20,2)");
        }
    }
}
