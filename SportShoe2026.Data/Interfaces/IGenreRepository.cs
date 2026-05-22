using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Interfaces
{
    public interface IGenreRepository
    {
        
            IEnumerable<Genre> GetAll();
        
    }
}
