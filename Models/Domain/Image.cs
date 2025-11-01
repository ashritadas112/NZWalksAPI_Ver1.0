using System.ComponentModel.DataAnnotations.Schema;

namespace NZWalksAPI_Ver1._0.Models.Domain
{
    public class Image
    {
        public Guid ID { get; set; }

        [NotMapped]
        public IFormFile File { get; set; }
        public string FileName {  get; set; }
        public string? FileDescription { get; set; }
        public string FileExtension { get; set; }

        public long FileSizeInBytes {  get; set; }
        public string FilePath { get; set; }

    }
}
