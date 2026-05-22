using SportShoe2026.Entities;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.DTOs.Sport;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Mappers
{
    public static class SportMapper
    {
        public static SportUpdateDto ToSportUpdateDto(Sport sport)
        {
            return new SportUpdateDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName,
            };
        }

        public static SportListDto ToSportListDto(Sport sport)
        {
            return new SportListDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName,
            };
        }
       
        public static Sport ToEntity(SportUpdateDto sportDto)
        {
            return new Sport
            {
                SportId = sportDto.SportId,
                SportName = sportDto.SportName,
            };
        }
        public static Sport ToEntity(SportCreateDto sportDto)
        {
            return new Sport
            {
                SportName = sportDto.SportName
            };
        }
        public static SportDetailsDto ToSportDetailsDto(Sport sport)
        {
            return new SportDetailsDto
            {
                SportId = sport.SportId,
                SportName = sport.SportName,
            };
        }
    }
}

