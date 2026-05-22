using Microsoft.EntityFrameworkCore;
using SportShoe2026.Entities;
using System.Drawing;

namespace SportShoe2026.Data
{
    public class SportShoeDbContext:DbContext
    {
        public DbSet<Brand> Brands { get; set; }

        public DbSet<Sport> Sports { get; set; }

        public DbSet<SIZe> SIZes { get; set; }

        public DbSet<Genre> Genres { get; set; }

        public DbSet<SportShoe> SportShoes { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog=ShoesDb2026; Trusted_Connection=true; TrustServerCertificate=true;");

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SportShoe>().ToTable("Shoes");
            modelBuilder.Entity<SportShoe>().HasKey(s => s.ShoeId);
            modelBuilder.Entity<SportShoe>(entity =>
            {
                entity.HasOne(d => d.SIZe)
                      .WithMany()
                      .HasForeignKey(d => d.SIZeId);
            });

            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SportShoeDbContext).Assembly);

            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
    }
}

    