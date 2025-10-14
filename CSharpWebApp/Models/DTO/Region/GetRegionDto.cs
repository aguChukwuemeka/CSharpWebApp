namespace WebAppAPI.Models.DTO.Region;

public class GetRegionDto
{
    public Guid Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public string? RegionImageUrl { get; set; }
}