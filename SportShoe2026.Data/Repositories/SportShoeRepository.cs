using Microsoft.EntityFrameworkCore;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Repositories
{
    public class SportShoeRepository : ISportShoeRepository
       
    {
        private readonly SportShoeDbContext _context;
        public SportShoeRepository(SportShoeDbContext context)
        {
            _context = context;
        }
        public void Add(SportShoe shoe)
        {
            _context.SportShoes.Add(shoe);
        }

        public void Delete(int id)
        {
            var shoe =
                _context.SportShoes.Find(id);

            if (shoe != null)
            {
                shoe.Active = false;
            }
        }

        public bool ExistSameSportShoe(string model, int brandId, int sizeId, int? sportShoeId = null)
        
        {
                return _context.SportShoes
                    .Any(s =>s.Model == model && s.BrandId == brandId &&
                    s.SIZeId == sizeId &&
                    (sportShoeId == null ||
                     s.ShoeId != sportShoeId));
            
        }

        public List<SportShoe> GetAll()
        {
            return _context.SportShoes
            .Include(s => s.Brand)
            .Include(s => s.Genre)
            .Include(s => s.Sport)
            .Include(s => s.SIZe)
            .Where(s => s.Active)
            .AsNoTracking()
            .ToList();
        }

        public List<SportShoe> GetByBrand(int brandId)
        {
            return _context.SportShoes.Include(s => s.Brand)
                   .Include(s => s.SIZe)
                   .Include(s => s.Sport)
                   .Include(s => s.Genre)
                   .Where(s => s.BrandId == brandId && s.Active)
                   .AsNoTracking()
                   .ToList();
        }

        public SportShoe? GetById(int id)
        {
            return _context.SportShoes
                .Include(s => s.Brand)
                .Include(s => s.Genre)
                .Include(s => s.Sport)
                .FirstOrDefault(s => s.ShoeId == id);
        }

        public List<SportShoe> GetBySize(int sizeId)
        {
            return _context.SportShoes
                .Include(s => s.Brand)
                .Include(s => s.Genre)
                .Include(s => s.Sport)
                .Include(s => s.SIZe)
                .Where(s => s.SIZeId == sizeId && s.Active)
                .AsNoTracking()
                .ToList();
        
        }

        public List<SportShoe> GetBySport(int sportId)
        {
            return _context.SportShoes.Include(s => s.Brand)
               .Include(s => s.SIZe)
               .Include(s => s.Sport)
               .Include(s => s.Genre)
               .Where(s => s.SportId == sportId && s.Active)
               .AsNoTracking()
               .ToList();
        }

        public List<SportShoe> OrderByBrand()
        {
            return _context.SportShoes.Include(s => s.Brand)
                .Include(s => s.SIZe)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Where(s => s.Active)
                .OrderBy(s => s.Brand.BrandName)
                .AsNoTracking()
                .ToList();
        }

        public List<SportShoe> OrderByModel()
        {
            return _context.SportShoes.Include(s => s.Brand)
                .Include(s => s.SIZe)
                .Include(s => s.Sport)
                .Include(s => s.Genre)
                .Where(s => s.Active)
                .OrderBy(s => s.Model)
                .AsNoTracking()
                .ToList();
        }

        public List<SportShoe> OrderByPrice()
        {
            return _context.SportShoes.Include(s => s.Brand)
                    .Include(s => s.SIZe)
                    .Include(s => s.Sport)
                    .Include(s => s.Genre)
                    .Where(s => s.Active)
                    .OrderBy(s => s.Price)
                    .AsNoTracking()
                    .ToList();
        }

        public IQueryable<SportShoe> Query()
        {
            return _context.SportShoes
                .Include(s => s.Brand)
                .Include(s => s.Genre)
                .Include(s => s.Sport)
                .AsNoTracking()
                .AsQueryable();
        }

        public void Update(SportShoe shoe)
        {
            _context.SportShoes.Update(shoe);
        }
    }
}
