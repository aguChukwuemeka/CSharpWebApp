namespace WebAppAPI.Models.Domain;


public class Walk
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required double LengthInKm { get; set; }
    public string? WalkImageUrl { get; set; }

    // Foreign keys
    public required Guid DifficultyId { get; set; }
    public required Guid RegionId { get; set; }   // FK property (Guid)

    // Navigation properties
    public required Difficulty Difficulty { get; set; }
    public required Region Region { get; set; }
}