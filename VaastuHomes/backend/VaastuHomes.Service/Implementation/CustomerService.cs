using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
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
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly DBContext _context;


        public CustomerService(ICustomerRepository repository, DBContext context)
        {
            _repository = repository;
            _context = context;
        }

        // Convert entity → DTO
        private CustomerReadDto ToDto(Customer c)
        {
            return new CustomerReadDto
            {
                CustomerId = c.CustomerId,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email,
                City = c.City,
                Budget = c.Budget,
                InterestedPropertyTypeId = c.InterestedPropertyTypeId,
                InterestedLocationId = c.InterestedLocationId,
                Notes = c.Notes,
                CreatedAt = c.CreatedAt
            };
        }

        // 1. CREATE
        public async Task<ApiResponse<CustomerReadDto>> CreateAsync(CustomerCreateDto dto)
        {

            if (string.IsNullOrWhiteSpace(dto.Name))
                return new ApiResponse<CustomerReadDto>(false, "Name is required");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                return new ApiResponse<CustomerReadDto>(false, "Phone number is required");

            var existingPhone = await _context.Customers
                .FirstOrDefaultAsync(c => c.Phone == dto.Phone);

            if (existingPhone != null)
                return new ApiResponse<CustomerReadDto>(false, $"Phone number is already assigned to customer: {existingPhone.Name}");

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email))
                    return new ApiResponse<CustomerReadDto>(false, "Invalid email format");
            }

            var existingEmail = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == dto.Email);

            if (existingEmail != null)
            {
                return new ApiResponse<CustomerReadDto>(false, $"Email '{dto.Email}' is already assigned to customer '{dto.Name}'");
            }

            if (dto.Budget < 0)
                return new ApiResponse<CustomerReadDto>(false, "Budget cannot be negative");

            var property = await _context.PropertyTypes
                .FirstOrDefaultAsync(p => p.PropertyTypeId == dto.InterestedPropertyTypeId);

            if (property == null)
                return new ApiResponse<CustomerReadDto>(false, "Property type not found");

            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationId == dto.InterestedLocationId);

            if (location == null)
                return new ApiResponse<CustomerReadDto>(false, "Location not found");

            var customer = new Customer
            {
                Name = dto.Name,
                Phone = dto.Phone,
                Email = dto.Email,
                City = dto.City,
                Budget = dto.Budget,
                InterestedPropertyTypeId = dto.InterestedPropertyTypeId,
                InterestedLocationId = dto.InterestedLocationId,
                Notes = dto.Notes,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var repoResponse = await _repository.CreateAsync(customer);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<CustomerReadDto>(false, repoResponse.Message);

            return new ApiResponse<CustomerReadDto>(true, "Customer created successfully", ToDto(repoResponse.Result));
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetAllAsync()
        {
            var repoResponse = await _repository.GetAllAsync();

            if (!repoResponse.IsSuccess)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, repoResponse.Message);

            var result = repoResponse.Result.Select(c => ToDto(c));

            return new ApiResponse<IEnumerable<CustomerReadDto>>(true, "Customers retrieved", result);
        }

        // 3. GET BY ID
        public async Task<ApiResponse<CustomerReadDto>> GetByIdAsync(int id)
        {
            var repoResponse = await _repository.GetByIdAsync(id);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<CustomerReadDto>(false, repoResponse.Message);

            return new ApiResponse<CustomerReadDto>(true, "Customer retrieved", ToDto(repoResponse.Result));
        }

        // 4. UPDATE
        public async Task<ApiResponse<CustomerReadDto>> UpdateAsync(int id, CustomerUpdateDto dto)
        {

            if (string.IsNullOrWhiteSpace(dto.Name))
                return new ApiResponse<CustomerReadDto>(false, "Name is required");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                return new ApiResponse<CustomerReadDto>(false, "Phone number is required");

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(dto.Email))
                    return new ApiResponse<CustomerReadDto>(false, "Invalid email format");
            }

            var existing = await _repository.GetByIdAsync(id);

            if (!existing.IsSuccess)
                return new ApiResponse<CustomerReadDto>(false, "Customer not found");

            var property = await _context.PropertyTypes
                .FirstOrDefaultAsync(p => p.PropertyTypeId == dto.InterestedPropertyTypeId);

            if (property==null)
                return new ApiResponse<CustomerReadDto>(false, "Property type not found");

            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationId == dto.InterestedLocationId);

            if (location==null)
                return new ApiResponse<CustomerReadDto>(false, "location not found");

            var phone = await _context.Customers
                .FirstOrDefaultAsync(c => c.Phone == dto.Phone && c.CustomerId != id);

            if (phone != null)
            {
                return new ApiResponse<CustomerReadDto>(false,$"Phone number is already assigned to customer: {phone.Name}");
            }

            var existingEmail = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == dto.Email);

            if (existingEmail != null && existingEmail.CustomerId != id)
            {
                return new ApiResponse<CustomerReadDto>(false, $"Email '{dto.Email}' is already assigned to customer '{dto.Name}'"); 
            }


            var customer = existing.Result;

            // manual update
            customer.Name = dto.Name;
            customer.Phone = dto.Phone;
            customer.Email = dto.Email;
            customer.City = dto.City;
            customer.Budget = dto.Budget;
            customer.InterestedPropertyTypeId = dto.InterestedPropertyTypeId;
            customer.InterestedLocationId = dto.InterestedLocationId;
            customer.Notes = dto.Notes;

            var repoResponse = await _repository.UpdateAsync(customer);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<CustomerReadDto>(false, repoResponse.Message);

            return new ApiResponse<CustomerReadDto>(true, "Customer updated successfully", ToDto(repoResponse.Result));
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (!customer.IsSuccess || customer.Result == null)
                return new ApiResponse<bool>(false, "Customer not found.");

            var repoResponse = await _repository.DeleteAsync(id);
            return repoResponse.IsSuccess
                ? new ApiResponse<bool>(true, "Customer deleted successfully", true)
                : new ApiResponse<bool>(false, repoResponse.Message);
        }

        // 6. SEARCH
        public async Task<ApiResponse<IEnumerable<CustomerReadDto>>> SearchAsync(string query)
        {
            var repoResponse = await _repository.SearchAsync(query);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, repoResponse.Message);

            var result = repoResponse.Result.Select(c => ToDto(c));

            return new ApiResponse<IEnumerable<CustomerReadDto>>(true, "Search completed", result);
        }

        // 7. BY PROPERTY TYPE
        public async Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetByPropertyTypeAsync(int propertyTypeId)
        {
            var propertyType = await _context.PropertyTypes
                .FirstOrDefaultAsync(p => p.PropertyTypeId == propertyTypeId);

            if (propertyType == null)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, "Property type not found.");

            var repoResponse = await _repository.GetByPropertyTypeAsync(propertyTypeId);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, repoResponse.Message);

            var result = repoResponse.Result.Select(c => ToDto(c));

            if (!result.Any()) 
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, "No customers found for this property type.");

            return new ApiResponse<IEnumerable<CustomerReadDto>>(true, "Filtered by property type", result);
        }

        // 8. BY LOCATION
        public async Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetByLocationAsync(int locationId)
        {
            var location = await _context.Locations
                .FirstOrDefaultAsync(l => l.LocationId == locationId);

            if (location == null)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, "location not found");

            var repoResponse = await _repository.GetByLocationAsync(locationId);

            if (!repoResponse.IsSuccess)
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, repoResponse.Message);

            var result = repoResponse.Result.Select(c => ToDto(c));

            if (!result.Any()) 
                return new ApiResponse<IEnumerable<CustomerReadDto>>(false, "No customers found for this location.");


            return new ApiResponse<IEnumerable<CustomerReadDto>>(true, "Filtered by location", result);
        }
    }

}
