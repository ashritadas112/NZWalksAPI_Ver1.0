using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class AddRegionRequestDto
    {
        [Required]
        [MaxLength(4, ErrorMessage ="Code must not be more than 4 charater")]
        public required String Code { get; set; }

        [Required]
        public required string Name { get; set; }
        public required String RegionImageUrl { get; set; }
    }
}
