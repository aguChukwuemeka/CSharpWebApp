using WebAppAPI.Models.Domain;
using WebAppAPI.Repository.Enum;

namespace WebAppAPI.Repository.Interface;

public interface IRegionRepository
{
    Task<List<Region>> GetAllAsync();
    Task<Region?> GetByIdAsync(Guid id);
    Task<ResponseResult> CreateAsync(Region region);
    Task<Region?> UpdateAsync(Guid id, Region region);
    Task<ResponseResult> DeleteAsync(Guid id);
}