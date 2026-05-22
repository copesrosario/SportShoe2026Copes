using SportShoe2026.Entities;
using SportShoe2026.Service.DTOs.Brand;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Mappers
{
    public static class BrandMapper
    {
        public static BrandListDto ToBrandListDto(Brand brand)
        {
            return new BrandListDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
            };
        }
        public static BrandUpdateDto ToBrandUpdateDto(Brand brand)
        {
            return new BrandUpdateDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
            };
        }
        public static Brand ToEntity(BrandCreateDto brandDto)
        {
            return new Brand
            {
                BrandName = brandDto.BrandName,
            };
        }

    }
}
