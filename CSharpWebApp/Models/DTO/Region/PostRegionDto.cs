namespace WebAppAPI.Models.DTO.Region;

public class PostRegionDto
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? RegionImageUrl { get; set; }
}