using FluentValidation;
using SportShoe2026.Data;
using SportShoe2026.Entities;
using SportShoe2026.Service.Common;
using SportShoe2026.Service.DTOs.Size;
using SportShoe2026.Service.Interfaces;
using SportShoe2026.Service.Mappers;
using SportShoe2026.Service.Validators;

namespace SportShoe2026.Service.Services
{
    public class SizeService : ISizeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<SIZe> _validator;       
        public SizeService(IUnitOfWork unitOfWork, IValidator<SIZe> validation)
        {
            _unitOfWork = unitOfWork;
            _validator = validation;
        }
        public Result<List<SizeListDto>> GetAll()       
        {
            var sizes = _unitOfWork.SIZes.GetAll()
                .Select(s => SizeMapper
                .ToSizeListDto(s))
                .ToList();
            return Result<List<SizeListDto>>.Success(sizes);
        }

        public Result<SizeListDto> GetById(int id)
        {
            var size = _unitOfWork.SIZes.GetById(id);
            if (size == null) return Result<SizeListDto>.Failure("Size not found!!");
            return Result<SizeListDto>.Success(SizeMapper.ToSizeListDto(size));
        }

        public Result<SizeUpdateDto> GetForUpdate(int id)
        {
            var size = _unitOfWork.SIZes.GetById(id);
            if (size == null) return Result<SizeUpdateDto>.Failure("Size not found");
            return Result<SizeUpdateDto>.Success(SizeMapper.ToSizeUpdateDto(size));
        }

        public Result Update(SizeUpdateDto sizeUpdate)

        {
            var sizeToValidate = SizeMapper.toEntity(sizeUpdate);
            var result = _validator.Validate(sizeToValidate);
            if (!result.IsValid)
            {
                return Result.Failure(result.Errors.Select(e => e.ErrorMessage).ToList());
            }

            SIZe? size = _unitOfWork.SIZes.GetById(sizeUpdate.SizeId);
            if (size == null)
            {
                return Result.Failure("Size not found");
            }

            size.Number = sizeUpdate.Number;

            if (_unitOfWork.SIZes.ExistSize(size.Number, size.SIZeId))
            {
                return Result.Failure("Size already exist!!!");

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
