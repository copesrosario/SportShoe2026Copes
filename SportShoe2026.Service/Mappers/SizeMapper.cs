using SportShoe2026.Entities;
using SportShoe2026.Service.DTOs.Size;

namespace SportShoe2026.Service.Mappers
{
    public static class SizeMapper
    {
        public static SizeListDto ToSizeListDto(SIZe size)
        {
            return new SizeListDto
            {
                SizeId = size.SIZeId,
                Number = size.Number,
            };
        }
        public static SizeUpdateDto ToSizeUpdateDto(SIZe size)
        {
            return new SizeUpdateDto
            {
                SizeId = size.SIZeId,
                Number = size.Number,
            };
        }


        public static SIZe toEntity(SizeUpdateDto dto)
        {
            return new SIZe
            {
                SIZeId = dto.SizeId,
                Number = dto.Number,
                
            };
        }
    }
}

