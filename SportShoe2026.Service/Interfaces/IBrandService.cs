using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Brand;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Interfaces
{
    public interface IBrandService
    {
        Result<List<BrandListDto>> GetAll();
        Result<BrandListDto> GetById(int id);
        Result <BrandUpdateDto> GetForUpdate (int id);
        Result Add(BrandCreateDto brandDto);
        Result Update(BrandUpdateDto brandDto);
        Result Delete(int id);
    }
}
