using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface ICustomerRepository
    {
        Task<ApiResponse<Customer>> CreateAsync(Customer customer);
        Task<ApiResponse<IEnumerable<Customer>>> GetAllAsync();
        Task<ApiResponse<Customer>> GetByIdAsync(int id);
        Task<ApiResponse<Customer>> UpdateAsync(Customer customer);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<Customer>>> SearchAsync(string query);
        Task<ApiResponse<IEnumerable<Customer>>> GetByPropertyTypeAsync(int propertyTypeId);
        Task<ApiResponse<IEnumerable<Customer>>> GetByLocationAsync(int locationId);
    }

}
