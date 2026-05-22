using Microsoft.EntityFrameworkCore;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Repositories
{
    public class SportRepository : ISportRepository
    {
        private readonly SportShoeDbContext _context;
        public SportRepository(SportShoeDbContext context)
        {
            _context = context;
        }
        public void Add(Sport sport)
        {
            _context.Sports.Add(sport);
        }

        public void Delete(int id)
        {
            var sport = _context.Sports.Find(id);
            if (sport == null!) return;
            _context.Sports.Remove(sport);
        }

        public bool Exist(string SportName, int? sportId = null)
        {
            Sport? sport;
            if (sportId == null)
            {
                sport = _context.Sports.FirstOrDefault(a =>
                      a.SportName == SportName);
            }
            else
            {
                sport = _context.Sports.FirstOrDefault(a =>
                     a.SportName == SportName && a.SportId != sportId);
            }
            return sport != null;
        }

        public List<Sport> GetAll()
        {
            return _context.Sports
                .AsNoTracking()
                .ToList();
        }

        public Sport? GetById(int id)
        {
            return _context.Sports.Find(id);
        }

        public void Update(Sport sport)
        {
            _context.Sports.Update(sport);
        }
    }
}
