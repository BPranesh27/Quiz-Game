using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Interface;
using VaastuHomes.Service.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Service.Implementation
{
    public class BuilderService : IBuilderService
    {
        private readonly IBuilderRepository _repository;
        private readonly DBContext _context;

        public BuilderService(IBuilderRepository repository, DBContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Convert entity → DTO
        private async Task<BuilderReadDto> ToDtoAsync(Builder builder)
        {
            var propertyCount = await _context.Properties
                .Where(p => p.BuilderId == builder.BuilderId)
                .CountAsync();

            return new BuilderReadDto
            {
                BuilderId = builder.BuilderId,
                Name = builder.Name,
                Phone = builder.Phone,
                Email = builder.Email,
                Address = builder.Address,
                CreatedAt = builder.CreatedAt,
                PropertyCount = propertyCount
            };
        }

        // 1. CREATE
        public async Task<ApiResponse<BuilderReadDto>> CreateAsync(BuilderCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return new ApiResponse<BuilderReadDto>(false, "Name is required");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                return new ApiResponse<BuilderReadDto>(false, "Phone number is required");

            var existingPhone = await _context.Builders
                .FirstOrDefaultAsync(b => b.Phone == dto.Phone);

            if (existingPhone != null)
                return new ApiResponse<BuilderReadDto>(false, $"Phone number is already assigned to builder: {existingPhone.Name}");

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email))
                    return new ApiResponse<BuilderReadDto>(false, "Invalid email format");

                var existingEmail = await _context.Builders
                    .FirstOrDefaultAsync(b => b.Email == dto.Email);

                if (existingEmail != null)
                    return new ApiResponse<BuilderReadDto>(false, $"Email '{dto.Email}' is already assigned to builder '{existingEmail.Name}'");
            }

            var builder = new Builder
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _repository.CreateAsync(builder);

            if (!result.IsSuccess)
                return new ApiResponse<BuilderReadDto>(false, result.Message);

            var builderDto = await ToDtoAsync(builder);
            return new ApiResponse<BuilderReadDto>(true, "Builder created successfully", builderDto);
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<BuilderReadDto>>> GetAllAsync()
        {
            var result = await _repository.GetAllAsync();

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<BuilderReadDto>>(false, result.Message);

            var buildersDto = new List<BuilderReadDto>();
            foreach (var builder in result.Result.Where(b => b.IsActive == true))
            {
                buildersDto.Add(await ToDtoAsync(builder));
            }

            return new ApiResponse<IEnumerable<BuilderReadDto>>(true, "Builders retrieved", buildersDto);
        }

        // 3. GET BY ID
        public async Task<ApiResponse<BuilderReadDto>> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);

            if (!result.IsSuccess)
                return new ApiResponse<BuilderReadDto>(false, result.Message);

            if (!result.Result.IsActive==true)
                return new ApiResponse<BuilderReadDto>(false, "Builder is inactive");

            var builderDto = await ToDtoAsync(result.Result);
            return new ApiResponse<BuilderReadDto>(true, "Builder retrieved", builderDto);
        }

        // 4. UPDATE
        public async Task<ApiResponse<BuilderReadDto>> UpdateAsync(int id, BuilderUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return new ApiResponse<BuilderReadDto>(false, "Name is required");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                return new ApiResponse<BuilderReadDto>(false, "Phone number is required");

            var getResult = await _repository.GetByIdAsync(id);
            if (!getResult.IsSuccess)
                return new ApiResponse<BuilderReadDto>(false, getResult.Message);

            var builder = getResult.Result;

            if (!builder.IsActive==true)
                return new ApiResponse<BuilderReadDto>(false, "Cannot update an inactive builder");

            // Check if phone is already assigned to another builder
            if (builder.Phone != dto.Phone)
            {
                var existingPhone = await _context.Builders
                    .FirstOrDefaultAsync(b => b.Phone == dto.Phone && b.BuilderId != id && b.IsActive == true);

                if (existingPhone != null)
                    return new ApiResponse<BuilderReadDto>(false, $"Phone number is already assigned to builder: {existingPhone.Name}");
            }

            // Validate and check email
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email))
                    return new ApiResponse<BuilderReadDto>(false, "Invalid email format");

                if (builder.Email != dto.Email)
                {
                    var existingEmail = await _context.Builders
                        .FirstOrDefaultAsync(b => b.Email == dto.Email && b.BuilderId != id && b.IsActive == true);

                    if (existingEmail != null)
                        return new ApiResponse<BuilderReadDto>(false, $"Email '{dto.Email}' is already assigned to builder '{existingEmail.Name}'");
                }
            }

            builder.Name = dto.Name;
            builder.Phone = dto.Phone;
            builder.Email = dto.Email;
            builder.Address = dto.Address;

            var updateResult = await _repository.UpdateAsync(builder);

            if (!updateResult.IsSuccess)
                return new ApiResponse<BuilderReadDto>(false, updateResult.Message);

            var builderDto = await ToDtoAsync(builder);
            return new ApiResponse<BuilderReadDto>(true, "Builder updated successfully", builderDto);
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            return result;
        }

        // 6. SEARCH
        public async Task<ApiResponse<IEnumerable<BuilderReadDto>>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new ApiResponse<IEnumerable<BuilderReadDto>>(false, "Search query is required");

            var result = await _repository.SearchAsync(query);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<BuilderReadDto>>(false, result.Message);

            var buildersDto = new List<BuilderReadDto>();
            foreach (var builder in result.Result.Where(b => b.IsActive == true))
            {
                buildersDto.Add(await ToDtoAsync(builder));
            }

            return new ApiResponse<IEnumerable<BuilderReadDto>>(true, "Search completed", buildersDto);
        }
    }
}
