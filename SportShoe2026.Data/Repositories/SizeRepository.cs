using Microsoft.EntityFrameworkCore;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;

namespace SportShoe2026.Data.Repositories
{
    public class SizeRepository : ISizeRepository
    {
        private readonly SportShoeDbContext _context;
        public SizeRepository(SportShoeDbContext context)
        {
            _context = context;
        }

        public bool ExistSize(decimal number, int sizeId)
        {

            return _context.SIZes.Any(s =>
                  s.Number == number &&
                  s.SIZeId != sizeId);
        }


        public List<SIZe> GetAll()
        {
            return _context.SIZes
                   .AsNoTracking().ToList();
        }

        public SIZe? GetById(int id)
        {
            return _context.SIZes.Find(id);
        }

        public void Update(SIZe size)
        {
            _context.SIZes.Update(size);
        }
    }
}
