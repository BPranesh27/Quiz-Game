using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;

namespace VaastuHomes.Service.Interface
{
    public interface IEnquiryService
    {
        Task<ApiResponse<EnquiryReadDto>> CreateAsync(EnquiryCreateDto dto);
        Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetAllAsync();
        Task<ApiResponse<EnquiryReadDto>> GetByIdAsync(int id);
        Task<ApiResponse<EnquiryReadDto>> UpdateAsync(int id, EnquiryUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByCustomerAsync(int customerId);
        Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByPropertyAsync(int propertyId);
        Task<ApiResponse<IEnumerable<EnquiryReadDto>>> GetByStatusAsync(string status);
        Task<ApiResponse<IEnumerable<EnquiryReadDto>>> SearchAsync(string query);
    }
}
