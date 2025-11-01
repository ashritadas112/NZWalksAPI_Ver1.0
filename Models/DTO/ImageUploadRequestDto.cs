using System.ComponentModel.DataAnnotations;

namespace NZWalksAPI_Ver1._0.Models.DTO
{
    public class ImageUploadRequestDto
    {
        [Required]
        public IFormFile File {  get; set; }
        [Required]
        public string FileName {  get; set; }

        public string? FileDescripttion {  get; set; }
    }
}
