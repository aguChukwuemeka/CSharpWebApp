using WebAppAPI.Models.Domain;
using WebAppAPI.Repository.Interface;

namespace CSharpWebApp.Repository;

public  class InMemoryRepository //: IRegionRepository
{
    public async Task<List<Region>> GetAllAsync()
    {
        return await Task.FromResult(new List<Region>()
            {
                new Region()
                {
                    Id = Guid.NewGuid(),
                    Name = "Region 1",
                    Code = "R1",
                    RegionImageUrl = "https://via.placeholder.com/150"
                }
            }
        );
    }
}
