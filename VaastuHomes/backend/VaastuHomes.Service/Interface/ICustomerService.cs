using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;

namespace VaastuHomes.Service.Interface
{
    public interface ICustomerService
    {
        Task<ApiResponse<CustomerReadDto>> CreateAsync(CustomerCreateDto dto);
        Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetAllAsync();
        Task<ApiResponse<CustomerReadDto>> GetByIdAsync(int id);
        Task<ApiResponse<CustomerReadDto>> UpdateAsync(int id, CustomerUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<CustomerReadDto>>> SearchAsync(string query);
        Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetByPropertyTypeAsync(int propertyTypeId);
        Task<ApiResponse<IEnumerable<CustomerReadDto>>> GetByLocationAsync(int locationId);
    }

}
