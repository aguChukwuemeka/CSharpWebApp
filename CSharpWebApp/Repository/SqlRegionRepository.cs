using Microsoft.EntityFrameworkCore;
using WebAppAPI.Data;
using WebAppAPI.Models.Domain;
using WebAppAPI.Repository.Enum;
using WebAppAPI.Repository.Interface;

namespace WebAppAPI.Repository;

public class SqlRegionRepository(WebApiDbContext dbContext): IRegionRepository
{
    public async Task<List<Region>> GetAllAsync()
    {
        return  await dbContext.Regions.ToListAsync();
    }
    
    public async Task<Region?> GetByIdAsync(Guid id)
    {
        return await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<ResponseResult> CreateAsync(Region region)
    {
        if (dbContext.Regions.Any(x => x.Code == region.Code))
            return ResponseResult.Exist(region);
        
        await dbContext.Regions.AddAsync(region);
        await dbContext.SaveChangesAsync();
        return await Task.FromResult(ResponseResult.Success(region));
    }
    
    public async Task<Region?> UpdateAsync(Guid id, Region region)
    {
        var existingRegion = await dbContext.Regions.FirstOrDefaultAsync(x => x.Id == id);
        if (existingRegion == null) return null;
        
        // Update the existing region
        existingRegion.Code = region.Code;
        existingRegion.Name = region.Name;
        existingRegion.RegionImageUrl = region.RegionImageUrl;

        await dbContext.SaveChangesAsync();
        return await Task.FromResult(existingRegion);
    }

    public async Task<ResponseResult> DeleteAsync(Guid id)
    {
        var existingRegion = await dbContext.Regions.FindAsync(id);
        if (existingRegion == null) return ResponseResult.NotFound();

        if (dbContext.Walks.Any(x => x.RegionId == id))
            return ResponseResult.InUse();
        
        dbContext.Regions.Remove(existingRegion);
        await dbContext.SaveChangesAsync();
        return await Task.FromResult(ResponseResult.Success(existingRegion)); 
    }
}   
