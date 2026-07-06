using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;

namespace VaastuHomes.Service.Interface
{
    public interface IBuilderService
    {
        Task<ApiResponse<BuilderReadDto>> CreateAsync(BuilderCreateDto dto);
        Task<ApiResponse<IEnumerable<BuilderReadDto>>> GetAllAsync();
        Task<ApiResponse<BuilderReadDto>> GetByIdAsync(int id);
        Task<ApiResponse<BuilderReadDto>> UpdateAsync(int id, BuilderUpdateDto dto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
        Task<ApiResponse<IEnumerable<BuilderReadDto>>> SearchAsync(string query);
    }
}
