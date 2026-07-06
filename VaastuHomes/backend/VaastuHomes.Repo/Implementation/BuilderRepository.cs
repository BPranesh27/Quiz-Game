using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.DTO.Common;
using VaastuHomes.Repo.Interface;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Repo.Implementation
{
    public class BuilderRepository : IBuilderRepository
    {
        private readonly DBContext _context;

        public BuilderRepository(DBContext context)
        {
            _context = context;
        }

        // 1. CREATE
        public async Task<ApiResponse<Builder>> CreateAsync(Builder builder)
        {
            try
            {
                builder.IsActive = true;
                await _context.Builders.AddAsync(builder);
                await _context.SaveChangesAsync();

                return new ApiResponse<Builder>(true, "Builder created successfully", builder);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Builder>(false, ex.Message);
            }
        }

        // 2. GET ALL
        public async Task<ApiResponse<IEnumerable<Builder>>> GetAllAsync()
        {
            try
            {
                var builders = await _context.Builders
                    .Include(b => b.Properties)
                    .Where(b => b.IsActive == true)
                    .OrderByDescending(b => b.BuilderId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Builder>>(true, "Builders retrieved", builders);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Builder>>(false, ex.Message);
            }
        }

        // 3. GET BY ID
        public async Task<ApiResponse<Builder>> GetByIdAsync(int id)
        {
            try
            {
                var builder = await _context.Builders
                    .Include(b => b.Properties)
                    .FirstOrDefaultAsync(b => b.BuilderId == id && b.IsActive == true);

                if (builder == null)
                    return new ApiResponse<Builder>(false, "Builder not found");

                return new ApiResponse<Builder>(true, "Builder retrieved", builder);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Builder>(false, ex.Message);
            }
        }

        // 4. UPDATE
        public async Task<ApiResponse<Builder>> UpdateAsync(Builder builder)
        {
            try
            {
                _context.Builders.Update(builder);
                await _context.SaveChangesAsync();

                return new ApiResponse<Builder>(true, "Builder updated successfully", builder);
            }
            catch (Exception ex)
            {
                return new ApiResponse<Builder>(false, ex.Message);
            }
        }

        // 5. DELETE
        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var builder = await _context.Builders
                    .Include(b => b.Properties)
                    .FirstOrDefaultAsync(b => b.BuilderId == id && b.IsActive == true);

                if (builder == null)
                    return new ApiResponse<bool>(false, "Builder not found");

                if (builder.Properties.Any())
                    return new ApiResponse<bool>(false, $"Cannot delete builder with {builder.Properties.Count} properties");

                // Soft delete
                builder.IsActive = false;

                _context.Builders.Update(builder);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Builder deactivated successfully", true);
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(false, ex.Message);
            }
        }

        // 6. SEARCH
        public async Task<ApiResponse<IEnumerable<Builder>>> SearchAsync(string query)
        {
            try
            {
                var builders = await _context.Builders
                    .Include(b => b.Properties)
                    .Where(b => b.IsActive == true && 
                           (b.Name.Contains(query) || b.Phone.Contains(query) || b.Email.Contains(query)))
                    .OrderByDescending(b => b.BuilderId)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<Builder>>(true, "Search completed", builders);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<Builder>>(false, ex.Message);
            }
        }

        // 7. GET PROPERTY COUNT
        public async Task<ApiResponse<int>> GetPropertyCountAsync(int builderId)
        {
            try
            {
                var count = await _context.Properties
                    .Where(p => p.BuilderId == builderId)
                    .CountAsync();

                return new ApiResponse<int>(true, "Property count retrieved", count);
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>(false, ex.Message);
            }
        }
    }
}
