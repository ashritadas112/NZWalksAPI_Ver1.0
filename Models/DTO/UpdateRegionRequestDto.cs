using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage ="Please input minum 3 value charater")]
        [MaxLength(3, ErrorMessage = "Please input maximun 3 value charater")]
        public required String Code { get; set; }

        [Required]
        [MaxLength(40, ErrorMessage = "Please input maximun 40 value charater")]
        public required string Name { get; set; }

        [Required]
        public required String RegionImageUrl { get; set; }
    }
}
