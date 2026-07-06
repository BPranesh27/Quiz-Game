using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface IBuilderRepository
    {
        Task<ApiResponse<Builder>> CreateAsync(Builder builder);
        Task<ApiResponse<IEnumerable<Builder>>> GetAllAsync();
        Task<ApiResponse<Builder>> GetByIdAsync(int id);
        Task<ApiResponse<Builder>> UpdateAsync(Builder builder);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<Builder>>> SearchAsync(string query);
        Task<ApiResponse<int>> GetPropertyCountAsync(int builderId);
    }
}
