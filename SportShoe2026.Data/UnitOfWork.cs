using SportShoe2026.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SportShoeDbContext _context;
        public UnitOfWork(SportShoeDbContext context, 
            IBrandRepository brands, ISportRepository sports,
            ISizeRepository sizes, IGenreRepository genres,
            ISportShoeRepository sportshoes)
        {
            _context = context;
            Brands = brands;
            Sports = sports;
            SIZes = sizes;
            Genres= genres;
            SportShoes = sportshoes;

        }
        public IBrandRepository Brands {  get; }
        public ISportRepository Sports { get; }

        public ISizeRepository SIZes {  get; }

        public ISportShoeRepository SportShoes {  get; }

        public IGenreRepository Genres {  get; }

        

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
