using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Implementation;
using VaastuHomes.Repo.Interface;
using VaastuHomes.Service.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Service.Implementation
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _repo;

        public PropertyService(IPropertyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PropertyGetDto>> GetAllAsync(PropertyFilterDto filterDto)
        {
            return await _repo.GetAllAsync(filterDto);
        }

        public async Task<PropertyGetDto> GetByIdAsync(int propertyId)
        {
            return await _repo.GetByIdAsync(propertyId);
        }

        public async Task<bool> CreateAsync(PropertyCreateDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> UpdateAsync(PropertyUpdateDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> SoftDeleteAsync(int propertyId)
        {
            return await _repo.SoftDeleteAsync(propertyId);
        }

        public async Task<IEnumerable<PropertyGetDto>> GetByBuilderAsync(int builderId)
        {
            return await _repo.GetByBuilderAsync(builderId);
        }

        public async Task<IEnumerable<PropertyGetDto>> GetByLocationAsync(string location)
        {
            return await _repo.GetByLocationAsync(location);
        }
    }
}
