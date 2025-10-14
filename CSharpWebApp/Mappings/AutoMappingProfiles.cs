using AutoMapper;
using WebAppAPI.Models.Domain;
using WebAppAPI.Models.DTO.Region;

namespace WebAppAPI.Mappings;

public class AutoMappingProfiles : Profile
{
    public AutoMappingProfiles()
    {
        CreateMap<Region, GetRegionDto>().ReverseMap();
        CreateMap<PostRegionDto, Region>().ReverseMap();
    }
}
