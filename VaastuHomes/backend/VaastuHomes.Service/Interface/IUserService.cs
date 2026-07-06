using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;

namespace VaastuHomes.Service.Interface
{
    public interface IUserService
    {
        Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllAsync();
        Task<ApiResponse<UserResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<UserResponseDto>> CreateAsync(UserCreateDto dto);
        Task<ApiResponse<UserResponseDto>> UpdateAsync(int id, UserUpdateDto dto);
        Task<ApiResponse<bool>> UpdatePasswordAsync(int id, UserPasswordUpdateDto dto);
        Task<ApiResponse<bool>> DeactivateAsync(int id);
        Task<ApiResponse<bool>> ActivateAsync(int id);
    }

}
