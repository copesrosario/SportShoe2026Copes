using SportShoe2026.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data
{
    public interface IUnitOfWork
    {
        IBrandRepository Brands { get; }
        ISportRepository Sports { get; }
        ISizeRepository SIZes {  get; }
        ISportShoeRepository SportShoes { get; }
        IGenreRepository Genres { get; }

        void Save();
    }
}
