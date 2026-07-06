using Microsoft.EntityFrameworkCore;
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

namespace VaastuHomes.Service.Implementation
{
    public class EnquiryService : IEnquiryService
    {
        private readonly IEnquiryRepository _repository;
        private readonly DBContext _context;

        public EnquiryService(IEnquiryRepository repository, DBContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Convert entity → DTO
        private EnquiryReadDto ToDto(Enquiry enquiry)
        {
            return new EnquiryReadDto
            {
                EnquiryId = enquiry.EnquiryId,
                CustomerId = enquiry.CustomerId,
                CustomerName = enquiry.Customer?.Name,
                PropertyId = enquiry.PropertyId,
                PropertyTitle = enquiry.Property?.Title,
                EnquiryDate = enquiry.EnquiryDate,
                Notes = enquiry.Notes,
                Status = enquiry.Status
            };
        }

        // 1. CREATE
        public async Task<ApiResponse<EnquiryReadDto>> CreateAsync(EnquiryCreateDto dto)
        {
            if (dto.CustomerId <= 0)
                return new ApiResponse<EnquiryReadDto>(false, "Customer ID is required");

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerId == dto.CustomerId);

            if (customer == null)
                return new ApiResponse<EnquiryReadDto>(false, "Customer not found");

            if (dto.PropertyId.HasValue && dto.PropertyId > 0)
            {
                var property = await _context.Properties
                    .FirstOrDefaultAsync(p => p.PropertyId == dto.PropertyId);

                if (property == null)
                    return new ApiResponse<EnquiryReadDto>(false, "Property not found");
            }

            var enquiry = new Enquiry
            {
                CustomerId = dto.CustomerId,
                PropertyId = dto.PropertyId,
                Notes = dto.Notes,
                EnquiryDate = DateTime.UtcNow,
                Status = "New Enquiry"
            };

            var result = await _repository.CreateAsync(enquiry);

            if (!result.IsSuccess)
                return new ApiResponse<EnquiryReadDto>(false, result.Message);

            var enquiryDto = ToDto(result.Result);
            return new ApiResponse<EnquiryReadDto>(true, "Enquiry created successfully", enquiryDto);
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetAllAsync()
        {
            var result = await _repository.GetAllAsync();

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, result.Message);

            var enquiriesDto = result.Result.Select(e => ToDto(e)).ToList();
            return new ApiResponse<IEnumerable<EnquiryReadDto>>(true, "Enquiries retrieved", enquiriesDto);
        }

        // 3. GET BY ID
        public async Task<ApiResponse<EnquiryReadDto>> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);

            if (!result.IsSuccess)
                return new ApiResponse<EnquiryReadDto>(false, result.Message);

            var enquiryDto = ToDto(result.Result);
            return new ApiResponse<EnquiryReadDto>(true, "Enquiry retrieved", enquiryDto);
        }

        // 4. UPDATE
        public async Task<ApiResponse<EnquiryReadDto>> UpdateAsync(int id, EnquiryUpdateDto dto)
        {
            var getResult = await _repository.GetByIdAsync(id);

            if (!getResult.IsSuccess)
                return new ApiResponse<EnquiryReadDto>(false, getResult.Message);

            var enquiry = getResult.Result;

            if (dto.PropertyId.HasValue && dto.PropertyId > 0)
            {
                var property = await _context.Properties
                    .FirstOrDefaultAsync(p => p.PropertyId == dto.PropertyId);

                if (property == null)
                    return new ApiResponse<EnquiryReadDto>(false, "Property not found");

                enquiry.PropertyId = dto.PropertyId;
            }

            enquiry.Notes = dto.Notes;
            
            if (!string.IsNullOrWhiteSpace(dto.Status))
            {
                enquiry.Status = dto.Status;
            }

            var updateResult = await _repository.UpdateAsync(enquiry);

            if (!updateResult.IsSuccess)
                return new ApiResponse<EnquiryReadDto>(false, updateResult.Message);

            var enquiryDto = ToDto(enquiry);
            return new ApiResponse<EnquiryReadDto>(true, "Enquiry updated successfully", enquiryDto);
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var result = await _repository.DeleteAsync(id);
            return result;
        }

        // 6. GET BY CUSTOMER
        public async Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByCustomerAsync(int customerId)
        {
            var result = await _repository.GetByCustomerAsync(customerId);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, result.Message);

            var enquiriesDto = result.Result.Select(e => ToDto(e)).ToList();
            return new ApiResponse<IEnumerable<EnquiryReadDto>>(true, "Enquiries retrieved", enquiriesDto);
        }

        // 7. GET BY PROPERTY
        public async Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByPropertyAsync(int propertyId)
        {
            var result = await _repository.GetByPropertyAsync(propertyId);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, result.Message);

            var enquiriesDto = result.Result.Select(e => ToDto(e)).ToList();
            return new ApiResponse<IEnumerable<EnquiryReadDto>>(true, "Enquiries retrieved", enquiriesDto);
        }

        // 8. GET BY STATUS
        public async Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByStatusAsync(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, "Status is required");

            var result = await _repository.GetByStatusAsync(status);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, result.Message);

            var enquiriesDto = result.Result.Select(e => ToDto(e)).ToList();
            return new ApiResponse<IEnumerable<EnquiryReadDto>>(true, "Enquiries retrieved", enquiriesDto);
        }

        // 9. SEARCH
        public async Task<ApiResponse<IEnumerable<EnquiryReadDto>>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, "Search query is required");

            var result = await _repository.SearchAsync(query);

            if (!result.IsSuccess)
                return new ApiResponse<IEnumerable<EnquiryReadDto>>(false, result.Message);

            var enquiriesDto = result.Result.Select(e => ToDto(e)).ToList();
            return new ApiResponse<IEnumerable<EnquiryReadDto>>(true, "Search completed", enquiriesDto);
        }
    }
}
