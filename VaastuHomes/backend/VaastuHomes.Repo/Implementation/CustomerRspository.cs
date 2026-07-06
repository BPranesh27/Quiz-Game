using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.Repo.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Implementation
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly DBContext _context;

        public CustomerRepository(DBContext context)
        {
            _context = context;
        }

        // 1. CREATE
        public async Task<ApiResponse<Customer>> CreateAsync(Customer customer)
        {
            try
            {
                await _context.Customers.AddAsync(customer);
                await _context.SaveChangesAsync();

                return new ApiResponse<Customer>(true, "Customer created successfully", customer);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Customer>(false, ex.Message);
            }
        }

        // 2. GET ALL ACTIVE
        public async Task<ApiResponse<IEnumerable<Customer>>> GetAllAsync()
        {
            try
            {
                var customers = await _context.Customers
                    .Where(c => c.IsActive==true)
                    .OrderByDescending(c => c.CustomerId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Customer>>(true, "Customers retrieved", customers);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Customer>>(false, ex.Message);
            }
        }

        // 3. GET BY ID
        public async Task<ApiResponse<Customer>> GetByIdAsync(int id)
        {
            try
            {
                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.CustomerId == id && c.IsActive==true);

                if (customer == null)
                    return new ApiResponse<Customer>(false, "Customer not found");

                return new ApiResponse<Customer>(true, "Customer retrieved", customer);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Customer>(false, ex.Message);
            }
        }

        // 4. UPDATE
        public async Task<ApiResponse<Customer>> UpdateAsync(Customer customer)
        {
            try
            {
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();

                return new ApiResponse<Customer>(true, "Customer updated successfully", customer);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Customer>(false, ex.Message);
            }
        }

        // 5. SOFT DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id);

                if (customer == null)
                    return new ApiResponse<bool>(false, "Customer not found");

                customer.IsActive = false;
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Customer deleted successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ex.Message);
            }
        }

        // 6. SEARCH
        public async Task<ApiResponse<IEnumerable<Customer>>> SearchAsync(string query)
        {
            try
            {
                query = query.ToLower();

                var customers = await _context.Customers
                    .Where(c =>
                        c.IsActive == true &&
                        (
                            c.Name.ToLower().Contains(query) ||
                            c.Phone.Contains(query) ||
                            c.Email.ToLower().Contains(query) ||
                            c.City.ToLower().Contains(query)
                        )
                    )
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Customer>>(true, "Search completed", customers);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Customer>>(false, ex.Message);
            }
        }

        // 7. FILTER BY PROPERTY TYPE
        public async Task<ApiResponse<IEnumerable<Customer>>> GetByPropertyTypeAsync(int propertyTypeId)
        {
            try
            {
                var customers = await _context.Customers
                    .Where(c => c.IsActive == true && c.InterestedPropertyTypeId == propertyTypeId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Customer>>(true, "Customers filtered by property type", customers);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Customer>>(false, ex.Message);
            }
        }

        // 8. FILTER BY LOCATION
        public async Task<ApiResponse<IEnumerable<Customer>>> GetByLocationAsync(int locationId)
        {
            try
            {
                var customers = await _context.Customers
                    .Where(c => c.IsActive == true && c.InterestedLocationId == locationId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Customer>>(true, "Customers filtered by location", customers);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Customer>>(false, ex.Message);
            }
        }
    }

}
