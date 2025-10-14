using System.ComponentModel.DataAnnotations;

namespace WebAppAPI.Models.DTO.Region;

public class PutRegionDto
{
    public string Code { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    public string? RegionImageUrl { get; set; }
}