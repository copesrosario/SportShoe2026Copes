using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.DTOs.Size;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Interfaces
{
    public interface ISizeService
    {
        Result<List<SizeListDto>> GetAll();
        Result<SizeListDto> GetById(int id);
        Result<SizeUpdateDto> GetForUpdate(int id);
        Result Update (SizeUpdateDto sizeUpdate);
    }
}
