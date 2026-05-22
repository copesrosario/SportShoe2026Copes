using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;


namespace SportShoe2026.Data.Configurations
{
    public class SizeEntityTypeConfiguration:IEntityTypeConfiguration<SIZe>
       
        {
        public void Configure(EntityTypeBuilder<SIZe> builder)
        {
            builder.Property(s => s.Number)
                .HasColumnName("SizeNumber")
                .IsRequired();

            builder.HasIndex(s => s.Number)
                .IsUnique();
        }
    }
    }


