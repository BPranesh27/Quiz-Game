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
    public class VisitingRepository : IVisitingRepository
    {
        private readonly DBContext _context;

        public VisitingRepository(DBContext context)
        {
            _context = context;
        }

        // 1. CREATE
        public async Task<ApiResponse<Visiting>> CreateAsync(Visiting visiting)
        {
            try
            {
                await _context.Visitings.AddAsync(visiting);
                await _context.SaveChangesAsync();

                return new ApiResponse<Visiting>(true, "Visiting created successfully", visiting);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Visiting>(false, ex.Message);
            }
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<Visiting>>> GetAllAsync()
        {
            try
            {
                var visitings = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .OrderByDescending(v => v.VisitingId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Visiting>>(true, "Visitings retrieved", visitings);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Visiting>>(false, ex.Message);
            }
        }

        // 3. GET BY ID
        public async Task<ApiResponse<Visiting>> GetByIdAsync(int id)
        {
            try
            {
                var visiting = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .FirstOrDefaultAsync(v => v.VisitingId == id);

                if (visiting == null)
                    return new ApiResponse<Visiting>(false, "Visiting not found");

                return new ApiResponse<Visiting>(true, "Visiting retrieved", visiting);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Visiting>(false, ex.Message);
            }
        }

        // 4. UPDATE
        public async Task<ApiResponse<Visiting>> UpdateAsync(Visiting visiting)
        {
            try
            {
                _context.Visitings.Update(visiting);
                await _context.SaveChangesAsync();

                return new ApiResponse<Visiting>(true, "Visiting updated successfully", visiting);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Visiting>(false, ex.Message);
            }
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var visiting = await _context.Visitings.FirstOrDefaultAsync(v => v.VisitingId == id);

                if (visiting == null)
                    return new ApiResponse<bool>(false, "Visiting not found");

                _context.Visitings.Remove(visiting);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Visiting deleted successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ex.Message);
            }
        }

        // 6. GET BY CUSTOMER
        public async Task<ApiResponse<IEnumerable<Visiting>>> GetByCustomerAsync(int customerId)
        {
            try
            {
                var visitings = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .Where(v => v.CustomerId == customerId)
                    .OrderByDescending(v => v.VisitingDate)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Visiting>>(true, "Visitings retrieved", visitings);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Visiting>>(false, ex.Message);
            }
        }

        // 7. GET BY PROPERTY
        public async Task<ApiResponse<IEnumerable<Visiting>>> GetByPropertyAsync(int propertyId)
        {
            try
            {
                var visitings = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .Where(v => v.PropertyId == propertyId)
                    .OrderByDescending(v => v.VisitingDate)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Visiting>>(true, "Visitings retrieved", visitings);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Visiting>>(false, ex.Message);
            }
        }

        // 8. GET BY STATUS
        public async Task<ApiResponse<IEnumerable<Visiting>>> GetByStatusAsync(string status)
        {
            try
            {
                var visitings = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .Where(v => v.VisitingStatus == status)
                    .OrderByDescending(v => v.VisitingDate)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Visiting>>(true, "Visitings retrieved", visitings);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Visiting>>(false, ex.Message);
            }
        }

        // 9. GET BY DATE RANGE
        public async Task<ApiResponse<IEnumerable<Visiting>>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var visitings = await _context.Visitings
                    .Include(v => v.Customer)
                    .Include(v => v.Property)
                    .Where(v => v.VisitingDate >= startDate && v.VisitingDate <= endDate)
                    .OrderByDescending(v => v.VisitingDate)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Visiting>>(true, "Visitings retrieved", visitings);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Visiting>>(false, ex.Message);
            }
        }
    }
}
