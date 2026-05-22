using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Interfaces
{
    public interface ISportRepository
    {
        List<Sport> GetAll();
        Sport? GetById(int id);
        void Add(Sport sport);
        void Delete(int id);
        void Update(Sport sport);

        bool Exist(string SportName, int? sportId = null);
    }
}
