using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Models;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }

        // 1. CREATE
        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> Create([FromBody] CustomerCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        // 2. GET ALL
        [HttpGet("GetAllCustomer")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        // 3. GET BY ID
        [HttpGet("GetAllCustomerById")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            return Ok(response);
        }

        // 4. UPDATE
        [HttpPut("UpdateCustomer")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerUpdateDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            return Ok(response);
        }

        // 5. DELETE (Soft Delete)
        [HttpDelete("DeleteCustomer")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            return Ok(response);
        }

        // 6. SEARCH
        [HttpGet("SearchCustomer")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            var response = await _service.SearchAsync(query);
            return Ok(response);
        }

        // 7. FILTER BY PROPERTY TYPE
        [HttpGet("FilterByPropertyId")]
        public async Task<IActionResult> GetByPropertyType(int propertyTypeId)
        {
            var response = await _service.GetByPropertyTypeAsync(propertyTypeId);
            return Ok(response);
        }

        // 8. FILTER BY LOCATION
        [HttpGet("FilterByLocationId")]
        public async Task<IActionResult> GetByLocation(int locationId)
        {
            var response = await _service.GetByLocationAsync(locationId);
            return Ok(response);
        }
    }
}
