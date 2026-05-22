using Microsoft.EntityFrameworkCore;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Repositories
{
    public class BrandRepository : IBrandRepository
    {
      private readonly SportShoeDbContext _context;
        public BrandRepository(SportShoeDbContext context)
        {
            _context = context;
        }
        public void Add(Brand brand)
        {
            _context.Brands.Add(brand);
        }

        public void Delete(int id)
        {
            var brand= _context.Brands.Find(id);
            if (brand == null!) return;
            _context.Brands.Remove(brand);
            
        }

        public bool Exist(string brandName, int? brandId = null)
        {
            Brand? brand;
            if (brandId == null)
            {
                brand = _context.Brands.FirstOrDefault(a =>
                      a.BrandName == brandName );
            }
            else
            {
                brand = _context.Brands.FirstOrDefault(a =>
                     a.BrandName == brandName && a.BrandId != brandId);
            }
            return brand != null;
        }

        public List<Brand> GetAll()
        {
            return _context.Brands
                .AsNoTracking().ToList();
        }

        public Brand? GetById(int id)
        {
            return _context.Brands.Find(id);
        }

        public void Update(Brand brand)
        {
            _context.Brands.Update(brand);
        }
    }
}
