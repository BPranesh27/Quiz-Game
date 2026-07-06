using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Implementation;
using VaastuHomes.Repo.Interface;
using VaastuHomes.Service.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepo, IPasswordHasher passwordHasher)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
        }

        public async Task<ApiResponse<IEnumerable<UserResponseDto>>> GetAllAsync()
        {
            var users = await _userRepo.GetAllAsync();

            var response = users.Select(u => new UserResponseDto
            {
                UserId = u.UserId,
                FullName = u.FullName,
                Username = u.Username,
                Phone = u.Phone,
                Email = u.Email,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });

            return new ApiResponse<IEnumerable<UserResponseDto>>(true, "Users fetched successfully", response);
        }

        public async Task<ApiResponse<UserResponseDto>> GetByIdAsync(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                return new ApiResponse<UserResponseDto>(false, "User not found");

            var dto = new UserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Username = user.Username,
                Phone = user.Phone,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return new ApiResponse<UserResponseDto>(true, "User fetched successfully", dto);
        }

        public async Task<ApiResponse<UserResponseDto>> CreateAsync(UserCreateDto dto)
        {
            var entity = new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Phone = dto.Phone,
                Email = dto.Email,
                PasswordHash = _passwordHasher.Hash(dto.Password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var insertResult = await _userRepo.AddAsync(entity);

            if (!insertResult)
                return new ApiResponse<UserResponseDto>(false, "Failed to create user");

            // Fetch again to get UserId
            var created = await _userRepo.GetByUsernameAsync(dto.Username);

            var response = new UserResponseDto
            {
                UserId = created.UserId,
                FullName = created.FullName,
                Username = created.Username,
                Phone = created.Phone,
                Email = created.Email,
                IsActive = created.IsActive,
                CreatedAt = created.CreatedAt
            };

            return new ApiResponse<UserResponseDto>(true, "User created successfully", response);
        }

        public async Task<ApiResponse<UserResponseDto>> UpdateAsync(int id, UserUpdateDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
            {
                return new ApiResponse<UserResponseDto>(false, "User not found");
            }

            // Update allowed fields
            user.FullName = dto.FullName;
            user.Phone = dto.Phone;
            user.Email = dto.Email;
            user.IsActive = dto.IsActive;

            var updated = await _userRepo.UpdateAsync(user);
            if (!updated)
            {
                return new ApiResponse<UserResponseDto>(false, "Failed to update user");
            }

            // Manually map to UserResponseDto
            var responseDto = new UserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Username = user.Username,
                Phone = user.Phone,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return new ApiResponse<UserResponseDto>(true, "User updated successfully", responseDto);
        }

        public async Task<ApiResponse<bool>> UpdatePasswordAsync(int id, UserPasswordUpdateDto dto)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                return new ApiResponse<bool>(false, "User not found");

            user.PasswordHash = _passwordHasher.Hash(dto.NewPassword);

            var result = await _userRepo.UpdateAsync(user);

            return new ApiResponse<bool>(result, result ? "Password updated successfully" : "Failed to update password", result);
        }

        public async Task<ApiResponse<bool>> DeactivateAsync(int id)
        {
            var result = await _userRepo.SoftDeleteAsync(id);

            return new ApiResponse<bool>(result, result ? "User deactivated" : "User not found", result);
        }

        public async Task<ApiResponse<bool>> ActivateAsync(int id)
        {
            var result = await _userRepo.ActivateAsync(id);

            return new ApiResponse<bool>(result, result ? "User activated" : "User not found", result);
        }
    }


}
