using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportShoe2026.Entities;

namespace SportShoe2026.Data.Configurations
{
    public class BrandEntityTypeConfiguration : IEntityTypeConfiguration<Brand>
    {

        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.Property(b => b.BrandName).IsRequired().HasMaxLength(50);

            builder.HasIndex(b => b.BrandName).IsUnique();
        }
    }
}

