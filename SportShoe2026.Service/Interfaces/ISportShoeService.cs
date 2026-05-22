using SportShoe2026.Entities;
using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.SportShoe;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Interfaces
{
    public interface ISportShoeService
    {
        Result<List<SportShoeListDto>> GetAll();

        Result<SportShoeDetailsDto> GetDetails(int id);

        Result<SportShoeUpdateDto> GetForUpdate(int id);

        Result Add(SportShoeCreateDto dto);

        Result Update(SportShoeUpdateDto dto);

        Result Delete(int id);
        Result<List<Genre>> GetGenres();

        Result<List<SportShoeListDto>> GetByBrand(int brandId);

        Result<List<SportShoeListDto>> GetBySport(int sportId);

        Result<List<SportShoeListDto>> GetBySize(int sizeId);

        Result<List<SportShoeListDto>> OrderByModel();

        Result<List<SportShoeListDto>> OrderByPrice();

        Result<List<SportShoeListDto>> OrderByBrand();
    }
}
