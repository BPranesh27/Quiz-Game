using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Interface;
using VaastuHomes.Service.Interface;
using VaastuHomes.SQLDBContext.Models;
using Microsoft.EntityFrameworkCore;

namespace VaastuHomes.Service.Implementation
{
    public class VisitingService : IVisitingService
    {
        private readonly IVisitingRepository _repository;
        private readonly DBContext _context;

        public VisitingService(IVisitingRepository repository, DBContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Convert entity → DTO
        private VisitingReadDto ToDto(Visiting visiting)
        {
            return new VisitingReadDto
            {
                VisitingId = visiting.VisitingId,
                CustomerId = visiting.CustomerId,
                CustomerName = visiting.Customer?.Name,
                PropertyId = visiting.PropertyId,
                PropertyTitle = visiting.Property?.Title,
                VisitingDate = visiting.VisitingDate,
                VisitingStatus = visiting.VisitingStatus,
                Feedback = visiting.Feedback
            };
        }

        // 1. CREATE
        public async Task<ApiResponse<VisitingReadDto>> CreateAsync(VisitingCreateDto dto)
        {
            if (dto.CustomerId <= 0)
                return new ApiResponse<VisitingReadDto>(false, "Customer ID is required");

            if (dto.PropertyId <= 0)
                return new ApiResponse<VisitingReadDto>(false, "Property ID is required");

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == dto.CustomerId);

            if (customer == null)
                return new ApiResponse<VisitingReadDto>(false, "Customer not found");

            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.PropertyId == dto.PropertyId);

            if (property == null)
                return new ApiResponse<VisitingReadDto>(false, "Property not found");

            var visiting = new Visiting
            {
                CustomerId = dto.CustomerId,
                PropertyId = dto.PropertyId,
                VisitingDate = dto.VisitingDate,
                VisitingStatus = dto.VisitingStatus,
                Feedback = dto.Feedback
            };

            var result = await _repository.CreateAsync(visiting);

            if (!result.IsSuccess)
                return new ApiResponse<VisitingReadDto>(false, result.Message);

            var visitingDto = ToDto(result.Result);
            return new ApiResponse<VisitingReadDto>(true, "Visiting created successfully", visitingDto);
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetAllAsync()
        {
            var result = await _repository.GetAllAsync();

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<VisitingReadDto>>(false, result.Message);

            var visitingsDto = result.Result.Select(v => ToDto(v)).ToList();
            return new ApiResponse<IEnumerable<VisitingReadDto>>(true, "Visitings retrieved", visitingsDto);
        }

        // 3. GET BY ID
        public async Task<ApiResponse<VisitingReadDto>> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);

            if (!result.IsSuccess)
                return new ApiResponse<VisitingReadDto>(false, result.Message);

            var visitingDto = ToDto(result.Result);
            return new ApiResponse<VisitingReadDto>(true, "Visiting retrieved", visitingDto);
        }

        // 4. UPDATE
        public async Task<ApiResponse<VisitingReadDto>> UpdateAsync(int id, VisitingUpdateDto dto)
        {
            var visiting = await _context.Visitings.FirstOrDefaultAsync(v => v.VisitingId == id);

            if (visiting == null)
                return new ApiResponse<VisitingReadDto>(false, "Visiting not found");

            if (dto.VisitingDate.HasValue)
                visiting.VisitingDate = dto.VisitingDate.Value;

            if (!string.IsNullOrEmpty(dto.VisitingStatus))
                visiting.VisitingStatus = dto.VisitingStatus;

            if (!string.IsNullOrEmpty(dto.Feedback))
                visiting.Feedback = dto.Feedback;

            var result = await _repository.UpdateAsync(visiting);

            if (!result.IsSuccess)
                return new ApiResponse<VisitingReadDto>(false, result.Message);

            var visitingDto = ToDto(result.Result);
            return new ApiResponse<VisitingReadDto>(true, "Visiting updated successfully", visitingDto);
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            return result;
        }

        // 6. GET BY CUSTOMER
        public async Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByCustomerAsync(int customerId)
        {
            var result = await _repository.GetByCustomerAsync(customerId);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<VisitingReadDto>>(false, result.Message);

            var visitingsDto = result.Result.Select(v => ToDto(v)).ToList();
            return new ApiResponse<IEnumerable<VisitingReadDto>>(true, "Visitings retrieved", visitingsDto);
        }

        // 7. GET BY PROPERTY
        public async Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByPropertyAsync(int propertyId)
        {
            var result = await _repository.GetByPropertyAsync(propertyId);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<VisitingReadDto>>(false, result.Message);

            var visitingsDto = result.Result.Select(v => ToDto(v)).ToList();
            return new ApiResponse<IEnumerable<VisitingReadDto>>(true, "Visitings retrieved", visitingsDto);
        }

        // 8. GET BY STATUS
        public async Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByStatusAsync(string status)
        {
            var result = await _repository.GetByStatusAsync(status);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<VisitingReadDto>>(false, result.Message);

            var visitingsDto = result.Result.Select(v => ToDto(v)).ToList();
            return new ApiResponse<IEnumerable<VisitingReadDto>>(true, "Visitings retrieved", visitingsDto);
        }

        // 9. GET BY DATE RANGE
        public async Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var result = await _repository.GetByDateRangeAsync(startDate, endDate);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<VisitingReadDto>>(false, result.Message);

            var visitingsDto = result.Result.Select(v => ToDto(v)).ToList();
            return new ApiResponse<IEnumerable<VisitingReadDto>>(true, "Visitings retrieved", visitingsDto);
        }
    }
}
