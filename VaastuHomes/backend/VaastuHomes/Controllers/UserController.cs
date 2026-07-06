using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Models;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _userService.GetAllAsync();
            return Ok(response);
        }

        [HttpGet("GetUserById")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _userService.GetByIdAsync(id);
            return Ok(response);
        }


        [HttpPost("CreateUser")]
        public async Task<IActionResult> Create([FromBody] UserCreateDto dto)
        {
            var response = await _userService.CreateAsync(dto);
            return Ok(response);
        }


        [HttpPut("UpdateUser")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDto dto)
        {
            var response = await _userService.UpdateAsync(id, dto);
            return Ok(response);
        }

        [HttpPut("UpdateUserPassword")]
        public async Task<IActionResult> UpdatePassword(int id, [FromBody] UserPasswordUpdateDto dto)
        {
            var response = await _userService.UpdatePasswordAsync(id, dto);
            return Ok(response);
        }


        [HttpDelete("DeleteUser")]
        public async Task<IActionResult> Deactivate(int id)
        {
            var response = await _userService.DeactivateAsync(id);
            return Ok(response);
        }


        [HttpPut("{id}/activate")]
        public async Task<IActionResult> Activate(int id)
        {
            var response = await _userService.ActivateAsync(id);
            return Ok(response);
        }
    }
}
