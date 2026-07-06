using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Models;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VisitingController : ControllerBase
    {
        private readonly IVisitingService _service;

        public VisitingController(IVisitingService service)
        {
            _service = service;
        }

        // 1. CREATE
        [HttpPost("CreateVisiting")]
        public async Task<IActionResult> Create([FromBody] VisitingCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        // 2. GET ALL
        [HttpGet("GetAllVisiting")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        // 3. GET BY ID
        [HttpGet("GetVisitingById")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            return Ok(response);
        }

        // 4. UPDATE
        [HttpPut("UpdateVisiting")]
        public async Task<IActionResult> Update(int id, [FromBody] VisitingUpdateDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            return Ok(response);
        }

        // 5. DELETE
        [HttpDelete("DeleteVisiting")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            return Ok(response);
        }

        // 6. GET BY CUSTOMER
        [HttpGet("GetVisitingByCustomer")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var response = await _service.GetByCustomerAsync(customerId);
            return Ok(response);
        }

        // 7. GET BY PROPERTY
        [HttpGet("GetVisitingByProperty")]
        public async Task<IActionResult> GetByProperty(int propertyId)
        {
            var response = await _service.GetByPropertyAsync(propertyId);
            return Ok(response);
        }

        // 8. GET BY STATUS
        [HttpGet("GetVisitingByStatus")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var response = await _service.GetByStatusAsync(status);
            return Ok(response);
        }

        // 9. GET BY DATE RANGE
        [HttpGet("GetVisitingByDateRange")]
        public async Task<IActionResult> GetByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var response = await _service.GetByDateRangeAsync(startDate, endDate);
            return Ok(response);
        }
    }
}
