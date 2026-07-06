using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.DTO.Common;
using VaastuHomes.Service.Implementation;
using VaastuHomes.Service.Interface;

namespace VaastuHomes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        // GET: api/property
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PropertyFilterDto filterDto)
        {
            var result = await _propertyService.GetAllAsync(filterDto);
            return Ok(result);
        }

        // GET: api/property/{propertyId}
        [HttpGet("{propertyId}")]
        public async Task<IActionResult> GetById(int propertyId)
        {
            var result = await _propertyService.GetByIdAsync(propertyId);
            if (result == null)
                return NotFound("Property not found");

            return Ok(result);
        }

        // POST: api/property
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PropertyCreateDto dto)
        {
            var isCreated = await _propertyService.CreateAsync(dto);

            if (!isCreated)
                return BadRequest("Failed to create property");

            return Ok("Property created successfully");
        }

        // PUT: api/property
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] PropertyUpdateDto dto)
        {
            var isUpdated = await _propertyService.UpdateAsync(dto);

            if (!isUpdated)
                return BadRequest("Failed to update property");

            return Ok("Property updated successfully");
        }

        // DELETE: api/property/{propertyId}
        [HttpDelete("{propertyId}")]
        public async Task<IActionResult> Delete(int propertyId)
        {
            var isDeleted = await _propertyService.SoftDeleteAsync(propertyId);

            if (!isDeleted)
                return BadRequest("Failed to delete property");

            return Ok("Property deleted successfully");
        }

        // GET: api/property/by-builder/{builderId}
        [HttpGet("by-builder/{builderId}")]
        public async Task<IActionResult> GetByBuilder(int builderId)
        {
            var result = await _propertyService.GetByBuilderAsync(builderId);
            return Ok(result);
        }

        // GET: api/property/by-location/{location}
        [HttpGet("by-location/{location}")]
        public async Task<IActionResult> GetByLocation(string location)
        {
            var result = await _propertyService.GetByLocationAsync(location);
            return Ok(result);
        }
    }
}
