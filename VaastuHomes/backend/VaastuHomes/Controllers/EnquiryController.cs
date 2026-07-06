using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Models;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnquiryController : ControllerBase
    {
        private readonly IEnquiryService _service;

        public EnquiryController(IEnquiryService service)
        {
            _service = service;
        }

        // 1. CREATE
        [HttpPost("CreateEnquiry")]
        public async Task<IActionResult> Create([FromBody] EnquiryCreateDto dto)
        {
            var response = await _service.CreateAsync(dto);
            return Ok(response);
        }

        // 2. GET ALL
        [HttpGet("GetAllEnquiry")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAllAsync();
            return Ok(response);
        }

        // 3. GET BY ID
        [HttpGet("GetEnquiryById")]
        public async Task<IActionResult> GetById(int id)
        {
            var response = await _service.GetByIdAsync(id);
            return Ok(response);
        }

        // 4. UPDATE
        [HttpPut("UpdateEnquiry")]
        public async Task<IActionResult> Update(int id, [FromBody] EnquiryUpdateDto dto)
        {
            var response = await _service.UpdateAsync(id, dto);
            return Ok(response);
        }

        // 5. DELETE
        [HttpDelete("DeleteEnquiry")]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _service.DeleteAsync(id);
            return Ok(response);
        }

        // 6. GET BY CUSTOMER
        [HttpGet("GetEnquiryByCustomer")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var response = await _service.GetByCustomerAsync(customerId);
            return Ok(response);
        }

        // 7. GET BY PROPERTY
        [HttpGet("GetEnquiryByProperty")]
        public async Task<IActionResult> GetByProperty(int propertyId)
        {
            var response = await _service.GetByPropertyAsync(propertyId);
            return Ok(response);
        }

        // 8. GET BY STATUS
        [HttpGet("GetEnquiryByStatus")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var response = await _service.GetByStatusAsync(status);
            return Ok(response);
        }

        // 9. SEARCH
        [HttpGet("SearchEnquiry")]
        public async Task<IActionResult> Search(string query)
        {
            var response = await _service.SearchAsync(query);
            return Ok(response);
        }
    }
}
