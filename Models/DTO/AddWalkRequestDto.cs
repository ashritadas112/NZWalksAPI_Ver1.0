using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class AddWalkRequestDto
    {
        //public Guid Id { get; set; }
        [Required]
        [MaxLength(10, ErrorMessage = "Name must having maximun length of 10")]
        public required String Name { get; set; }
        [Required]
        public required String Description { get; set; }
        [Required]
        public Double LengthInKm { get; set; }
        public string? WalkImageUrl { get; set; }

        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }
    }
}
