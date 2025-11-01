using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class UpdateWalkRegionRequestDto
    {
        [Required]
        [MaxLength(10, ErrorMessage ="Name must having maximun length of 10")]
        public required string Name { get; set; }
        [Required]
        public required string Description { get; set; }
        [Required]
        public double LengthInKm { get; set; }
        
        public string? WalkImageUrl { get; set; }

        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }
    }
}
