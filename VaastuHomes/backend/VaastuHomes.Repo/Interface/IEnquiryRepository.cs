using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface IEnquiryRepository
    {
        Task<ApiResponse<Enquiry>> CreateAsync(Enquiry enquiry);
        Task<ApiResponse<IEnumerable<Enquiry>>> GetAllAsync();
        Task<ApiResponse<Enquiry>> GetByIdAsync(int id);
        Task<ApiResponse<Enquiry>> UpdateAsync(Enquiry enquiry);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<Enquiry>>> GetByCustomerAsync(int customerId);
        Task<ApiResponse<IEnumerable<Enquiry>>> GetByPropertyAsync(int propertyId);
        Task<ApiResponse<IEnumerable<Enquiry>>> GetByStatusAsync(string status);
        Task<ApiResponse<IEnumerable<Enquiry>>> SearchAsync(string query);
    }
}
