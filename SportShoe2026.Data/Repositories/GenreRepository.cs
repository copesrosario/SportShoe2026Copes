using Microsoft.EntityFrameworkCore;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly SportShoeDbContext _context;

        public GenreRepository(SportShoeDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Genre> GetAll()
        {
            return _context.Genres.AsNoTracking().ToList();
        }
    }
}
