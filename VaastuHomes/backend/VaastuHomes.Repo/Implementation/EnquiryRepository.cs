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
    public class EnquiryRepository : IEnquiryRepository
    {
        private readonly DBContext _context;

        public EnquiryRepository(DBContext context)
        {
            _context = context;
        }

        // 1. CREATE
        public async Task<ApiResponse<Enquiry>> CreateAsync(Enquiry enquiry)
        {
            try
            {
                enquiry.EnquiryDate = DateTime.UtcNow;
                enquiry.Status = "New Enquiry";
                await _context.Enquiries.AddAsync(enquiry);
                await _context.SaveChangesAsync();

                return new ApiResponse<Enquiry>(true, "Enquiry created successfully", enquiry);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Enquiry>(false, ex.Message);
            }
        }

        // 2. GET ALL (Active only - excluding Deactivated)
        public async Task<ApiResponse<IEnumerable<Enquiry>>> GetAllAsync()
        {
            try
            {
                var enquiries = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .Where(e => e.Status != "Deactivated")
                    .OrderByDescending(e => e.EnquiryId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Enquiry>>(true, "Enquiries retrieved", enquiries);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Enquiry>>(false, ex.Message);
            }
        }

        // 3. GET BY ID
        public async Task<ApiResponse<Enquiry>> GetByIdAsync(int id)
        {
            try
            {
                var enquiry = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .FirstOrDefaultAsync(e => e.EnquiryId == id && e.Status != "Deactivated");

                if (enquiry == null)
                    return new ApiResponse<Enquiry>(false, "Enquiry not found");

                return new ApiResponse<Enquiry>(true, "Enquiry retrieved", enquiry);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Enquiry>(false, ex.Message);
            }
        }

        // 4. UPDATE
        public async Task<ApiResponse<Enquiry>> UpdateAsync(Enquiry enquiry)
        {
            try
            {
                _context.Enquiries.Update(enquiry);
                await _context.SaveChangesAsync();

                return new ApiResponse<Enquiry>(true, "Enquiry updated successfully", enquiry);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Enquiry>(false, ex.Message);
            }
        }

        // 5. DELETE (Soft Delete - Set Status to Deactivated)
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var enquiry = await _context.Enquiries
                    .FirstOrDefaultAsync(e => e.EnquiryId == id && e.Status != "Deactivated");

                if (enquiry == null)
                    return new ApiResponse<bool>(false, "Enquiry not found");

                enquiry.Status = "Deactivated";
                _context.Enquiries.Update(enquiry);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Enquiry deleted successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ex.Message);
            }
        }

        // 6. GET BY CUSTOMER
        public async Task<ApiResponse<IEnumerable<Enquiry>>> GetByCustomerAsync(int customerId)
        {
            try
            {
                var enquiries = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .Where(e => e.CustomerId == customerId && e.Status != "Deactivated")
                    .OrderByDescending(e => e.EnquiryId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Enquiry>>(true, "Enquiries retrieved", enquiries);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Enquiry>>(false, ex.Message);
            }
        }

        // 7. GET BY PROPERTY
        public async Task<ApiResponse<IEnumerable<Enquiry>>> GetByPropertyAsync(int propertyId)
        {
            try
            {
                var enquiries = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .Where(e => e.PropertyId == propertyId && e.Status != "Deactivated")
                    .OrderByDescending(e => e.EnquiryId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Enquiry>>(true, "Enquiries retrieved", enquiries);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Enquiry>>(false, ex.Message);
            }
        }

        // 8. GET BY STATUS
        public async Task<ApiResponse<IEnumerable<Enquiry>>> GetByStatusAsync(string status)
        {
            try
            {
                var enquiries = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .Where(e => e.Status == status && e.Status != "Deactivated")
                    .OrderByDescending(e => e.EnquiryId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Enquiry>>(true, "Enquiries retrieved", enquiries);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Enquiry>>(false, ex.Message);
            }
        }

        // 9. SEARCH
        public async Task<ApiResponse<IEnumerable<Enquiry>>> SearchAsync(string query)
        {
            try
            {
                var enquiries = await _context.Enquiries
                    .Include(e => e.Customer)
                    .Include(e => e.Property)
                    .Where(e => (e.Customer.Name.Contains(query) || 
                                e.Notes.Contains(query) || 
                                e.Status.Contains(query)) &&
                               e.Status != "Deactivated")
                    .OrderByDescending(e => e.EnquiryId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Enquiry>>(true, "Search completed", enquiries);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Enquiry>>(false, ex.Message);
            }
        }
    }
}
