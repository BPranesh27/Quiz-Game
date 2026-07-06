using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Models;
using VaastuHomes.Repo.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Implementation
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly DBContext _context;

        public PropertyRepository(DBContext context)
        {
            _context = context;
        }

        // Get All (with filters + excluding deleted)
        public async Task<IEnumerable<PropertyGetDto>> GetAllAsync(PropertyFilterDto filterDto)
        {
            var query = _context.Properties
                .Include(p => p.Builder)
                .Include(p => p.PropertyType)
                .Where(p => p.Status.ToLower() != "deleted")
                .AsQueryable();

            if (filterDto.BuilderId.HasValue)
                query = query.Where(p => p.BuilderId == filterDto.BuilderId);

            if (!string.IsNullOrWhiteSpace(filterDto.Location))
                query = query.Where(p => p.Location.Contains(filterDto.Location));

            if (filterDto.PropertyTypeId.HasValue)
                query = query.Where(p => p.PropertyTypeId == filterDto.PropertyTypeId);

            if (filterDto.MinPrice.HasValue)
                query = query.Where(p => p.Price >= filterDto.MinPrice.Value);

            if (filterDto.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= filterDto.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(filterDto.Title))
                query = query.Where(p => p.Title.Contains(filterDto.Title));

            return await query
                .Select(p => new PropertyGetDto
                {
                    PropertyId = p.PropertyId,
                    Title = p.Title,
                    Location = p.Location,
                    Description = p.Description,
                    Price = p.Price,
                    YoutubeUrl = p.YoutubeUrl,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    BuilderId = p.BuilderId,
                    BuilderName = p.Builder.Name,
                    PropertyTypeId = p.PropertyTypeId,
                    PropertyTypeName = p.PropertyType.TypeName
                })
                .ToListAsync();
        }

        // Get By Id
        public async Task<PropertyGetDto> GetByIdAsync(int propertyId)
        {
            return await _context.Properties
                .Include(p => p.Builder)
                .Include(p => p.PropertyType)
                .Where(p => p.PropertyId == propertyId && p.Status.ToLower() != "deleted")
                .Select(p => new PropertyGetDto
                {
                    PropertyId = p.PropertyId,
                    Title = p.Title,
                    Location = p.Location,
                    Description = p.Description,
                    Price = p.Price,
                    YoutubeUrl = p.YoutubeUrl,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    BuilderId = p.BuilderId,
                    BuilderName = p.Builder.Name,
                    PropertyTypeId = p.PropertyTypeId,
                    PropertyTypeName = p.PropertyType.TypeName
                })
                .FirstOrDefaultAsync();
        }

        // Create
        public async Task<bool> CreateAsync(PropertyCreateDto dto)
        {
            var property = new Property
            {
                Title = dto.Title,
                Location = dto.Location,
                Description = dto.Description,
                Price = dto.Price,
                YoutubeUrl = dto.YoutubeUrl,
                BuilderId = dto.BuilderId,
                PropertyTypeId = dto.PropertyTypeId,
                Status = dto.Status,
                CreatedAt = DateTime.Now
            };

            _context.Properties.Add(property);
            return await _context.SaveChangesAsync() > 0;
        }

        // Update
        public async Task<bool> UpdateAsync(PropertyUpdateDto dto)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.PropertyId == dto.PropertyId);

            if (property == null || property.Status.ToLower() == "deleted")
                return false;

            property.Title = dto.Title;
            property.Location = dto.Location;
            property.Description = dto.Description;
            property.Price = dto.Price;
            property.YoutubeUrl = dto.YoutubeUrl;
            property.BuilderId = dto.BuilderId;
            property.PropertyTypeId = dto.PropertyTypeId;
            property.Status = dto.Status;

            _context.Properties.Update(property);
            return await _context.SaveChangesAsync() > 0;
        }

        // Soft Delete
        public async Task<bool> SoftDeleteAsync(int propertyId)
        {
            var property = await _context.Properties.FirstOrDefaultAsync(p => p.PropertyId == propertyId);

            if (property == null)
                return false;

            property.Status = "deleted";
            _context.Properties.Update(property);

            return await _context.SaveChangesAsync() > 0;
        }

        // Get By Builder
        public async Task<IEnumerable<PropertyGetDto>> GetByBuilderAsync(int builderId)
        {
            return await _context.Properties
                .Include(p => p.Builder)
                .Include(p => p.PropertyType)
                .Where(p => p.BuilderId == builderId && p.Status.ToLower() != "deleted")
                .Select(p => new PropertyGetDto
                {
                    PropertyId = p.PropertyId,
                    Title = p.Title,
                    Location = p.Location,
                    Description = p.Description,
                    Price = p.Price,
                    YoutubeUrl = p.YoutubeUrl,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    BuilderId = p.BuilderId,
                    BuilderName = p.Builder.Name,
                    PropertyTypeId = p.PropertyTypeId,
                    PropertyTypeName = p.PropertyType.TypeName
                })
                .ToListAsync();
        }

        // Get By Location
        public async Task<IEnumerable<PropertyGetDto>> GetByLocationAsync(string location)
        {
            return await _context.Properties
                .Include(p => p.Builder)
                .Include(p => p.PropertyType)
                .Where(p => p.Location.Contains(location) && p.Status.ToLower() != "deleted")
                .Select(p => new PropertyGetDto
                {
                    PropertyId = p.PropertyId,
                    Title = p.Title,
                    Location = p.Location,
                    Description = p.Description,
                    Price = p.Price,
                    YoutubeUrl = p.YoutubeUrl,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    BuilderId = p.BuilderId,
                    BuilderName = p.Builder.Name,
                    PropertyTypeId = p.PropertyTypeId,
                    PropertyTypeName = p.PropertyType.TypeName
                })
                .ToListAsync();
        }
    }
}
