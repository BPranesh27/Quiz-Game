using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface IVisitingRepository
    {
        Task<ApiResponse<Visiting>> CreateAsync(Visiting visiting);
        Task<ApiResponse<IEnumerable<Visiting>>> GetAllAsync();
        Task<ApiResponse<Visiting>> GetByIdAsync(int id);
        Task<ApiResponse<Visiting>> UpdateAsync(Visiting visiting);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<Visiting>>> GetByCustomerAsync(int customerId);
        Task<ApiResponse<IEnumerable<Visiting>>> GetByPropertyAsync(int propertyId);
        Task<ApiResponse<IEnumerable<Visiting>>> GetByStatusAsync(string status);
        Task<ApiResponse<IEnumerable<Visiting>>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
