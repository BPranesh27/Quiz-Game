using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Models;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuilderController : ControllerBase
    {
        private readonly IBuilderService _service;

        public BuilderController(IBuilderService service)
        {
            _service = service;
        }

        // 1. CREATE
        [HttpPost("CreateBuilder")]
        public async Task<IActionResult> Create([FromBody] BuilderCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        // 2. GET ALL
        [HttpGet("GetAllBuilder")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        // 3. GET BY ID
        [HttpGet("GetBuilderById")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            return Ok(response);
        }

        // 4. UPDATE
        [HttpPut("UpdateBuilder")]
        public async Task<IActionResult> Update(int id, [FromBody] BuilderUpdateDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            return Ok(response);
        }

        // 5. DELETE
        [HttpDelete("DeleteBuilder")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            return Ok(response);
        }

        // 6. SEARCH
        [HttpGet("SearchBuilder")]
        public async Task<IActionResult> Search(string query)
        {
            var response = await _service.SearchAsync(query);
            return Ok(response);
        }
    }
}
