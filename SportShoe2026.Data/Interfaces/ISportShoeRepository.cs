using SportShoe2026.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Data.Interfaces
{
    public interface ISportShoeRepository
    {
        List<SportShoe> GetAll();

        IQueryable<SportShoe> Query();

        SportShoe? GetById(int id);

        void Add(SportShoe shoe);

        void Update(SportShoe shoe);

        void Delete(int id);

        bool ExistSameSportShoe(string model, int brandId, int sizeId, int? sportShoeId = null);

        List<SportShoe> GetByBrand(int brandId);

        List<SportShoe> GetBySport(int sportId);

        List<SportShoe> GetBySize(int sizeId);

        List<SportShoe> OrderByModel();

        List<SportShoe> OrderByPrice();

        List<SportShoe> OrderByBrand();
    }
}
