using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Models;
using VaastuHomes.DTO.Common;

namespace VaastuHomes.Service.Interface
{
    public interface IAuthService
    {
        Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId);
    }

}
