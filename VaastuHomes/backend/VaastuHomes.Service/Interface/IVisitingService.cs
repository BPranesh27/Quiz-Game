using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;

namespace VaastuHomes.Service.Interface
{
    public interface IVisitingService
    {
        Task<ApiResponse<VisitingReadDto>> CreateAsync(VisitingCreateDto dto);
        Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetAllAsync();
        Task<ApiResponse<VisitingReadDto>> GetByIdAsync(int id);
        Task<ApiResponse<VisitingReadDto>> UpdateAsync(int id, VisitingUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByCustomerAsync(int customerId);
        Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByPropertyAsync(int propertyId);
        Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByStatusAsync(string status);
        Task<ApiResponse<IEnumerable<VisitingReadDto>>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
