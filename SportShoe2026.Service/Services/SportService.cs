using FluentValidation;
using SportShoe2026.Data;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.DTOs.Sport;
using SportShoe2026.Service.Interfaces;
using SportShoe2026.Service.Mappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SportShoe2026.Service.Services 
{ 

    public class SportService : ISportService
    {
        private readonly IValidator<Sport> _validator;
        private readonly IUnitOfWork _unitOfWork;
        public SportService(ISportRepository repository,
            IValidator<Sport> validator,
            IUnitOfWork unitOfWork)
        {
            _validator = validator;
            _unitOfWork = unitOfWork;
        }

        public Result Add(SportCreateDto sportDto)
        {
            var sport = SportMapper.ToEntity(sportDto);

            var result = _validator.Validate(sport);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }
            if (_unitOfWork.Sports.Exist(sport.SportName))
            {
                return Result.Failure("Sport already exists.");
            }
            try
            {
                _unitOfWork.Sports.Add(sport);
                _unitOfWork.Save();
                return Result.Success();

            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);

            }
        }

        public Result Delete(int id)
        {
            var sport = _unitOfWork.Sports.GetById(id);
            if (sport == null)
            {
                return Result.Failure("Author not found.");
            }
            try
            {
                _unitOfWork.Sports.Delete(id);
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result<List<SportListDto>> GetAll()
        {
            var sports = _unitOfWork.Sports.GetAll()
            .Select(s => SportMapper.ToSportListDto(s))
                .ToList();
            return Result<List<SportListDto>>.Success(sports);
        }

        public Result<SportListDto> GetById(int sportId)
        {
            var sport = _unitOfWork.Sports.GetById(sportId);
            if (sport == null) return Result<SportListDto>.Failure("Sport not found");
            return Result<SportListDto>.Success(SportMapper.ToSportListDto(sport));
        }

        public Result<SportUpdateDto> GetForUpdate(int id)
        {
            var sport = _unitOfWork.Sports.GetById(id);
            if (sport == null) return Result<SportUpdateDto>.Failure("Sport not found");
            return Result<SportUpdateDto>.Success(SportMapper.ToSportUpdateDto(sport));

        }

        public Result Update(SportUpdateDto sportDto)
        {
            var sportToValidate = SportMapper.ToEntity(sportDto);
            var result = _validator.Validate(sportToValidate);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            Sport? sport = _unitOfWork.Sports.GetById(sportDto.SportId);
            if (sport == null)
            {
                return Result.Failure("Sport Not Found");

            }

            sport.SportName = sportDto.SportName;

            if (_unitOfWork.Sports.Exist(sport.SportName, sport.SportId))
            {
                return Result.Failure("Sport already exist!!!");

            }
            try
            {
                
                _unitOfWork.Save();
                return Result.Success();
            }
            catch (Exception ex)
            {

                return Result.Failure(ex.Message);
            }

        }
    }
}
    