using FluentValidation;
using Microsoft.Identity.Client;
using SportShoe2026.Data;
using SportShoe2026.Data.Interfaces;
using SportShoe2026.Entities;
using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Brand;
using SportShoe2026.Service.Interfaces;
using SportShoe2026.Service.Mappers;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace SportShoe2026.Service.Services
{
    public class BrandService : IBrandService
    {
        private readonly IValidator<Brand> _validator;
        private readonly IUnitOfWork _unitOfWork;
        public BrandService(IValidator<Brand> validator,
            IUnitOfWork unitOfWork)
        {
            _validator = validator;
            _unitOfWork = unitOfWork;
        }

        public Result Add(BrandCreateDto brandDto)
        {
            var brand = BrandMapper.ToEntity(brandDto);
            var result = _validator.Validate(brand);

            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }
            if (!_unitOfWork.Brands.Exist(brand.BrandName))
            {

            }
            try
            {
                _unitOfWork.Brands.Add(brand);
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
            var brand = _unitOfWork.Brands.GetById(id);
            if (brand == null)
            {
                return Result.Failure("Brand not found!!");
            }

            try
            {
                _unitOfWork.Brands.Delete(id);
                _unitOfWork.Save();
                return Result.Success();

            }
            catch (Exception ex)
            {
                return Result.Failure(ex.Message);
            }
        }

        public Result<List<BrandListDto>> GetAll()
        {
            var brands = _unitOfWork.Brands.GetAll()
                .Select(b => BrandMapper
                .ToBrandListDto(b))
                .ToList();
            return Result<List<BrandListDto>>.Success(brands);
        }

        public Result<BrandListDto> GetById(int id)
        {
            var brand = _unitOfWork.Brands.GetById(id);
            if (brand == null) return Result<BrandListDto>.Failure("Brand not found");
            return Result<BrandListDto>.Success(BrandMapper .ToBrandListDto(brand));
        }

        public Result<BrandUpdateDto >GetForUpdate(int id)
        {
            var brand = _unitOfWork.Brands.GetById(id);
            if (brand == null) return Result<BrandUpdateDto>.Failure("Brand not found");
            return Result<BrandUpdateDto>.Success(BrandMapper.ToBrandUpdateDto(brand));
        }

        public Result Update(BrandUpdateDto brandDto)
        {
              

            Brand? brand = _unitOfWork.Brands.GetById(brandDto.BrandId);
            if (brand == null)
            {
                return Result.Failure("Brand not found!!");
            }

            brand.BrandName = brandDto.BrandName;
            brand.Active = true;

            if (_unitOfWork.Brands.Exist(brand.BrandName, brand.BrandId))
            {
                return Result.Failure("Brand already exist");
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
