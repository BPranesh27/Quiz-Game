using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Interface;
using VaastuHomes.Service.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Service.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenGenerator _tokenGenerator;

        public AuthService(
            IUserRepository userRepo,
            IPasswordHasher passwordHasher,
            IJwtTokenGenerator tokenGenerator)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
            _tokenGenerator = tokenGenerator;
        }

        // ----------------------------------------------
        // REGISTER
        // ----------------------------------------------
        public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto)
        {
            // Validate email
            if (await _userRepo.EmailExistsAsync(dto.Email))
                return new ApiResponse<UserDto>(false, "Email already exists");

            // Validate username
            if (await _userRepo.UsernameExistsAsync(dto.Username))
                return new ApiResponse<UserDto>(false, "Username already exists");

            // Hash password
            var hash = _passwordHasher.Hash(dto.Password);

            var newUser = new User
            {
                FullName = dto.FullName,
                Username = dto.Username,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = hash,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepo.CreateAsync(newUser);

            var responseDto = new UserDto
            {
                UserId = createdUser.UserId,
                FullName = createdUser.FullName,
                Username = createdUser.Username,
                Email = createdUser.Email,
                Phone = createdUser.Phone,
                IsActive = createdUser.IsActive
            };

            return new ApiResponse<UserDto>(true, "Registration Successful", responseDto);
        }

        // ----------------------------------------------
        // LOGIN
        // ----------------------------------------------
        public async Task<ApiResponse<LoginResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);

            if (user == null)
                return new ApiResponse<LoginResponseDto>(false, "Invalid credentials");

            // Validate password
            var valid = _passwordHasher.Verify(dto.Password, user.PasswordHash);

            if (!valid)
                return new ApiResponse<LoginResponseDto>(false, "Invalid credentials");

            // Generate JWT token
            var token = _tokenGenerator.GenerateToken(user);

            var response = new LoginResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Token = token
            };

            return new ApiResponse<LoginResponseDto>(true, "Login Successful", response);
        }

        // ----------------------------------------------
        // GET USER BY ID
        // ----------------------------------------------
        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                return new ApiResponse<UserDto>(false, "User not found");

            var responseDto = new UserDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                IsActive = user.IsActive
            };

            return new ApiResponse<UserDto>(true, "User fetched successfully", responseDto);
        }
    }
}
