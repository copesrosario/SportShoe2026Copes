using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.DTOs.Sport;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Interfaces
{
    public interface ISportService
    {
        Result<List<SportListDto>> GetAll();
        Result<SportListDto> GetById(int sportId);
        Result<SportUpdateDto> GetForUpdate(int id);
        Result Add(SportCreateDto sportDto);
        Result Update(SportUpdateDto sportDto);
        Result Delete(int id);
       
    }
}
