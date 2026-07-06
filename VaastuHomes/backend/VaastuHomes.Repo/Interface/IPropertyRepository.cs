using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.DTO.Models;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Interface
{
    public interface IPropertyRepository
    {
        Task<IEnumerable<PropertyGetDto>> GetAllAsync(PropertyFilterDto filterDto);
        Task<PropertyGetDto> GetByIdAsync(int propertyId);
        Task<bool> CreateAsync(PropertyCreateDto dto);
        Task<bool> UpdateAsync(PropertyUpdateDto dto);
        Task<bool> SoftDeleteAsync(int propertyId);

        Task<IEnumerable<PropertyGetDto>> GetByBuilderAsync(int builderId);
        Task<IEnumerable<PropertyGetDto>> GetByLocationAsync(string location);
    }

}
