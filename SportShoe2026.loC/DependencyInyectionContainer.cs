using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportShoe2026.Data;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Data.Repositories;
using SportShoe2026.Entities;
using SportShoe2026.Service.Interfaces;
using SportShoe2026.Service.Services;
using SportShoe2026.Service.Validators;


namespace SportShoe2026.loC
{
    public static class DependencyInyectionContainer
    {

        public static IServiceProvider Configure()
        {
            var services = new ServiceCollection();



            services.AddDbContext<SportShoeDbContext>();


            services.AddScoped<IUnitOfWork, UnitOfWork>();



            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ISportRepository, SportRepository>();
            services.AddScoped<ISizeRepository, SizeRepository>();
            services.AddScoped<ISportShoeRepository, SportShoeRepository>();
            services.AddScoped<IGenreRepository, GenreRepository>();

            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ISportService, SportService>();
            services.AddScoped<ISizeService, SizeService>();
            services.AddScoped<ISportShoeService, SportShoeService>();

            services.AddScoped<IValidator<Brand>, BrandValidator>();
            services.AddScoped<IValidator<Sport>, SportValidator>();
            services.AddScoped<IValidator<SIZe>, SizeValidator>();
            services.AddScoped<IValidator<SportShoe>, SportShoeValidator>();

            return services.BuildServiceProvider();
        }
    }
}